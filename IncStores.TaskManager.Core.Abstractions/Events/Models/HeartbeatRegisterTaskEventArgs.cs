using System;

namespace IncStores.TaskManager.Core.Events.Models
{
    /// <summary>
    /// Event args used with the HeartBeatRegisterTaskEvent in the HeartbeatMediator.
    /// </summary>
    public class HeartbeatRegisterTaskEventArgs : EventArgs
    {
        #region "Constructors"
        /// <summary>
        /// Basic parameterless constructor.
        /// </summary>
        public HeartbeatRegisterTaskEventArgs() { }

        /// <summary>
        /// Easy arg set constructor.
        /// </summary>
        /// <param name="recipeId"><see cref="HeartbeatRegisterTaskEventArgs.RecipeId"/></param>
        /// <param name="taskName"><see cref="HeartbeatRegisterTaskEventArgs.TaskName"/></param>
        /// <param name="taskId"><see cref="HeartbeatRegisterTaskEventArgs.TaskId"/></param>
        /// <param name="isIndeterminate"><see cref="HeartbeatRegisterTaskEventArgs.IsIndeterminate"/></param>
        public HeartbeatRegisterTaskEventArgs(int recipeId, string taskName, Guid taskId, bool isIndeterminate = false)
        {
            this.RecipeId = RecipeId;
            this.TaskName = taskName;
            this.TaskId = taskId;
        }
        #endregion

        #region "Event Arg Properties"
        /// <summary>
        /// The recipe id that is processing this task.
        /// </summary>
        public int RecipeId { get; set; }

        /// <summary>
        /// The name of the task being processed.
        /// </summary>
        public string TaskName { get; set; }

        /// <summary>
        /// The auto-generated ID of the task being processed.
        /// </summary>
        public Guid TaskId { get; set; }

        /// <summary>
        /// Flag used to notify the UI that the progress isn't a simple 0-100% progress and to show
        /// the indeterminate progress bar.
        /// </summary>
        public bool IsIndeterminate { get; set; }
        #endregion
    }
}
