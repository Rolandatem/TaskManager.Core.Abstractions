namespace IncStores.TaskManager.Core.Enumerations
{
    /// <summary>
    /// An enum that reflects the time frequency for an IScheduledItem of the TaskScheduler.
    /// </summary>
    public enum TaskScheduleFrequencyEnum
    {
        /// <summary>
        /// Defines a scheduled request that runs hourly.
        /// </summary>
        Hourly,

        /// <summary>
        /// Defines a scheduled request that runs daily.
        /// </summary>
        Daily,

        /// <summary>
        /// Defines a scheduled request that runs weekly.
        /// </summary>
        Weekly,

        /// <summary>
        /// Defines a scheduled request that runs monthly.
        /// </summary>
        Monthly,

        /// <summary>
        /// Defines a scheduled request that runs hourly between a start and end time.
        /// </summary>
        HourlyRange,

        /// <summary>
        /// Defines a scheduled request that runs every X minutes.
        /// </summary>
        MinuteInterval
    }
}
