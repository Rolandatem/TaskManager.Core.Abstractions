using System;

namespace IncStores.TaskManager.Core.Exceptions
{
    /// <summary>
    /// Exception thrown by validation when a IScheduledItem is misconfigured.
    /// </summary>
    public class SchedulerConfigurationException : Exception
    {
        /// <summary>
        /// Creates a new SchedulerConfigurationException Exception.
        /// </summary>
        public SchedulerConfigurationException() { }

        /// <summary>
        /// Creates a new ScheduledConfigurationException Exception.
        /// </summary>
        /// <param name="message">A message describing the exception. Should be human readable for UI display.</param>
        public SchedulerConfigurationException(string message) : base(message) { }

        /// <summary>
        /// Creates a new ScheduledConfigurationException Exception.
        /// </summary>
        /// <param name="message">A message describing the exception. Should be human readble for UI display.</param>
        /// <param name="innerException">A caught exception when validation the IScheduledItem to be returned for tracing.</param>
        public SchedulerConfigurationException(string message, Exception innerException) : base(message, innerException) { }
    }
}
