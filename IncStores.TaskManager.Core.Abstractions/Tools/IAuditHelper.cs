using System;
using System.Threading.Tasks;

namespace IncStores.TaskManager.Core.Tools
{
    /// <summary>
    /// An interface that defines how to add information to the internal tools database
    /// audit table.
    /// </summary>
    public interface IAuditHelper
    {
        /// <summary>
        /// Adds audit information to the internal tools database audit table.
        /// </summary>
        /// <param name="message">The message to be recorded.</param>
        /// <param name="initiator">The method or tool that requested the action that is being audited.</param>
        /// <param name="groupKey">Optional. A string key used to group related information for easier moitoring. I.e.
        /// 'OrderTracking' could be used to group audited information about order tracking processes.
        /// default: null</param>
        /// <param name="auditDateTime">Optional. The date to record the process, not set by default in case user
        /// is recording based on past information.</param>
        /// <param name="additionalAuditData">Optional. Any data that the user wishes to include with the audit.</param>
        /// <returns></returns>
        Task AddAuditAsync(string message, string initiator, string groupKey = null, DateTime? auditDateTime = null, string additionalAuditData = null);
    }
}
