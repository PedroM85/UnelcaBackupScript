using System;
using System.Collections.Generic;
using Microsoft.Win32.TaskScheduler;
using UnelsoftBackupManager.Core.Interfaces;

namespace UnelsoftBackupManager.Services.Scheduler
{
    public class WinTaskSchedulerService : ISchedulerService
    {
        public void CreateTask(string taskName, string executablePath, string arguments, Core.Models.AppConfig config, string user, string password)
        {
            if (!config.ScheduleEnabled)
            {
                DeleteTask(taskName);
                return;
            }

            using (TaskService ts = new TaskService())
            {
                TaskDefinition td = ts.NewTask();
                td.RegistrationInfo.Description = "Unelsoft Backup Manager Auto-Schedule (Managed)";
                
                // --- Settings & Resilience ---
                td.Settings.DisallowStartIfOnBatteries = false;
                td.Settings.StopIfGoingOnBatteries = false;
                td.Settings.StartWhenAvailable = true;
                td.Settings.ExecutionTimeLimit = TimeSpan.FromHours(4);
                
                if (config.ScheduleRetryOnFailure)
                {
                    td.Settings.RestartCount = config.ScheduleRetryCount;
                    td.Settings.RestartInterval = TimeSpan.FromMinutes(config.ScheduleRetryIntervalMin);
                }

                // --- Triggers ---
                if (config.ScheduleMode == "Daily")
                {
                    foreach (var timeStr in config.ScheduleDailyTimes)
                    {
                        if (DateTime.TryParse(timeStr, out DateTime dt))
                        {
                            DailyTrigger daily = new DailyTrigger();
                            daily.StartBoundary = DateTime.Today + dt.TimeOfDay;
                            if (daily.StartBoundary < DateTime.Now) daily.StartBoundary = daily.StartBoundary.AddDays(1);
                            td.Triggers.Add(daily);
                        }
                    }
                }
                else if (config.ScheduleMode == "Weekly")
                {
                    if (DateTime.TryParse(config.ScheduleWeeklyTime, out DateTime time))
                    {
                        WeeklyTrigger weekly = new WeeklyTrigger();
                        weekly.StartBoundary = DateTime.Today + time.TimeOfDay;
                        weekly.DaysOfWeek = (DaysOfTheWeek)0; // Clear
                        foreach(var d in config.ScheduleWeeklyDays)
                        {
                            // Convert int (0=Sun) to DaysOfTheWeek flag
                             switch (d) {
                                case 0: weekly.DaysOfWeek |= DaysOfTheWeek.Sunday; break;
                                case 1: weekly.DaysOfWeek |= DaysOfTheWeek.Monday; break;
                                case 2: weekly.DaysOfWeek |= DaysOfTheWeek.Tuesday; break;
                                case 3: weekly.DaysOfWeek |= DaysOfTheWeek.Wednesday; break;
                                case 4: weekly.DaysOfWeek |= DaysOfTheWeek.Thursday; break;
                                case 5: weekly.DaysOfWeek |= DaysOfTheWeek.Friday; break;
                                case 6: weekly.DaysOfWeek |= DaysOfTheWeek.Saturday; break;
                             }
                        }
                        td.Triggers.Add(weekly);
                    }
                }
                else if (config.ScheduleMode == "Interval")
                {
                    if (DateTime.TryParse(config.ScheduleIntervalStartTime, out DateTime start))
                    {
                        DailyTrigger dt = new DailyTrigger();
                        dt.StartBoundary = DateTime.Today + start.TimeOfDay;
                        // For Interval triggers, we WANT the anchor to be today (e.g. 00:00) 
                        // so that the repetition (e.g. every 12h) calculates the next run correctly (e.g. 12:00 today).
                        // Do NOT add days if < Now.
                        
                        TimeSpan interval = (config.ScheduleIntervalUnit == "Hours" || config.ScheduleIntervalUnit == "Horas")
                            ? TimeSpan.FromHours(config.ScheduleIntervalValue) 
                            : TimeSpan.FromMinutes(config.ScheduleIntervalValue);
                        
                        dt.Repetition.Interval = interval;
                        dt.Repetition.Duration = TimeSpan.FromDays(1); // Repeat cycle for 24h then restart daily
                        td.Triggers.Add(dt);
                    }
                }

                // --- Action ---
                td.Actions.Add(new ExecAction(executablePath, arguments, null));

                // --- Registration ---
                TaskLogonType logonType = TaskLogonType.InteractiveToken;
                if (!string.IsNullOrEmpty(user) && !string.IsNullOrEmpty(password)) 
                    logonType = TaskLogonType.Password;
                else if (config.ScheduleRunAsService) 
                    logonType = TaskLogonType.S4U; // Service mode without pass (limited net access)

                ts.RootFolder.RegisterTaskDefinition(taskName, td, TaskCreation.CreateOrUpdate, user, password, logonType);
            }
        }

        public void DeleteTask(string taskName)
        {
            using (TaskService ts = new TaskService())
            {
                ts.RootFolder.DeleteTask(taskName, false);
            }
        }

        public ScheduledTaskInfo? GetTaskStatus(string taskName)
        {
            using (TaskService ts = new TaskService())
            {
                var task = ts.GetTask(taskName);
                if (task == null) return null;

                return new ScheduledTaskInfo
                {
                    Name = task.Name,
                    IsEnabled = task.Enabled,
                    NextRunTime = task.NextRunTime.ToString(),
                    TriggerTimes = GetTaskTriggers(task),
                    LastRunTime = task.LastRunTime,
                    LastTaskResult = task.LastTaskResult,
                    State = task.State.ToString()
                };
            }
        }

        private List<string> GetTaskTriggers(Microsoft.Win32.TaskScheduler.Task task)
        {
            var times = new List<string>();
            foreach (var trigger in task.Definition.Triggers)
            {
                if (trigger is DailyTrigger dt)
                {
                    times.Add(dt.StartBoundary.ToString("HH:mm"));
                }
                // También podríamos soportar TimeTrigger u otros si se decide ampliar
            }
            return times;
            }
    }
}
