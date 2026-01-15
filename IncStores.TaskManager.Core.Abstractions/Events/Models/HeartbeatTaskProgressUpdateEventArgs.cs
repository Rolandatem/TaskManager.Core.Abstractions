using System;

namespace IncStores.TaskManager.Core.Events.Models
{
    /// <summary>
    /// Event args used with the HeartbeatTaskProgressUpdateEvent in the HeartbeatMediator.
    /// </summary>
    public class HeartbeatTaskProgressUpdateEventArgs : EventArgs
    {
        #region "Constructors"
        /// <summary>
        /// Basic parameterless constructor.
        /// </summary>
        public HeartbeatTaskProgressUpdateEventArgs() { }

        /// <summary>
        /// Easy arg set constructor.
        /// </summary>
        /// <param name="recipeId"><see cref="HeartbeatTaskProgressUpdateEventArgs.RecipeId"/></param>
        /// <param name="taskId"><see cref="HeartbeatTaskProgressUpdateEventArgs.TaskId"/></param>
        /// <param name="progress"><see cref="HeartbeatTaskProgressUpdateEventArgs.Progress"/></param>
        public HeartbeatTaskProgressUpdateEventArgs(int recipeId, Guid taskId, int progress)
        {
            this.RecipeId = recipeId;
            this.TaskId = taskId;
            this.Progress = progress;
        }
        #endregion

        #region "Event Arg Properties"
        /// <summary>
        /// The id of the recipe that is processing this task.
        /// </summary>
        public int RecipeId { get; set; }

        /// <summary>
        /// The id of the task being processed.
        /// </summary>
        public Guid TaskId { get; set; }

        /// <summary>
        /// The new progress to set for the update.
        /// </summary>
        public int Progress { get; set; }
        #endregion
    }
}
