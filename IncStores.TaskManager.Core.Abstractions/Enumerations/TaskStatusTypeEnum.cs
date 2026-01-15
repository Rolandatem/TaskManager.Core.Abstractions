namespace IncStores.TaskManager.Core.Enumerations
{
    /// <summary>
    /// An enum that reflects that possible TaskStatusType sql table values.
    /// NOTE: If a new value is added to the sql table, this must be manually
    /// updated.
    /// </summary>
    public enum TaskStatusTypeEnum
    {
        /// <summary>
        /// Status indicating that a request has been made but has not yet been picked up by the TaskManager.
        /// </summary>
        Queued,

        /// <summary>
        /// Status indicating that a queued request has been picked up by the TaskManager and is being run
        /// by a TaskManager RecipeWorker.
        /// </summary>
        Working,

        /// <summary>
        /// Status indicating that a request has been sucessfully completed by a TaskManager RecipeWorker.
        /// </summary>
        Completed,

        /// <summary>
        /// Status indicating that a request was picked up an worked on by a TaskManager RecipeWorker, but
        /// failed by Exception or by validation.
        /// </summary>
        Faulted,

        /// <summary>
        /// Status indicating that a request was placed in a queued status, but was eventually canceled before
        /// it was picked up to run.
        /// </summary>
        Canceled
    }
}
