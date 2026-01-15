using System;

namespace IncStores.TaskManager.Core.Events.Models
{
    /// <summary>
    /// Event args used with the HeartbeatRecipeProgressEvent in the HearbeatMediator.
    /// </summary>
    public class HeartbeatRecipeProgressUpdateEventArgs : EventArgs
    {
        #region "Constructor"
        /// <summary>
        /// Basic parameterless constructor.
        /// </summary>
        public HeartbeatRecipeProgressUpdateEventArgs() { }

        /// <summary>
        /// Easy arg set constructor.
        /// </summary>
        /// <param name="workerNumber"><see cref="HeartbeatRecipeProgressUpdateEventArgs.WorkerNumber"/></param>
        /// <param name="recipeId"><see cref="HeartbeatRecipeProgressUpdateEventArgs.RecipeId"/></param>
        /// <param name="progress"><see cref="HeartbeatRecipeProgressUpdateEventArgs.Progress"/></param>
        public HeartbeatRecipeProgressUpdateEventArgs(int workerNumber, int recipeId, int progress)
        {
            this.WorkerNumber = workerNumber;
            this.RecipeId = recipeId;
            this.Progress = progress;
        }
        #endregion

        #region "Event Arg Properties"
        /// <summary>
        /// The worker number that is handling this recipe.
        /// </summary>
        public int WorkerNumber { get; set; }

        /// <summary>
        /// The recipe id is the taskrecipequeue table id that represents this recipe in the database.
        /// </summary>
        public int RecipeId { get; set; }

        /// <summary>
        /// The new progress to set for the update.
        /// </summary>
        public int Progress { get; set; }
        #endregion
    }
}
