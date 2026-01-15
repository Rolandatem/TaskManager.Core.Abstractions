using System;

namespace IncStores.TaskManager.Core.Events.Models
{
    /// <summary>
    /// Event args used with the HeartbeatRegisterRecipeEvent in the HeartbeatMediator.
    /// </summary>
    public class HeartbeatRegisterRecipeEventArgs : EventArgs
    {
        #region "Constructor"
        /// <summary>
        /// Basic parameterless constructor.
        /// </summary>
        public HeartbeatRegisterRecipeEventArgs() { }

        /// <summary>
        /// Easy arg set constructor.
        /// </summary>
        /// <param name="workerNumber"><see cref="HeartbeatRegisterRecipeEventArgs.WorkerNumber"/></param>
        /// <param name="recipeName"><see cref="HeartbeatRegisterRecipeEventArgs.RecipeName"/></param>
        /// <param name="recipeId"><see cref="HeartbeatRegisterRecipeEventArgs.RecipeId"/></param>
        /// <param name="isIndeterminate"><see cref="HeartbeatRegisterRecipeEventArgs.IsIndeterminate"/></param>
        public HeartbeatRegisterRecipeEventArgs(int workerNumber, string recipeName, int recipeId, bool isIndeterminate = false)
        {
            this.WorkerNumber = workerNumber;
            this.RecipeName = recipeName;
            this.RecipeId = recipeId;
        }
        #endregion

        #region "Event Arg Properties"
        /// <summary>
        /// The worker number that is handling this recipe.
        /// </summary>
        public int WorkerNumber { get; set; }

        /// <summary>
        /// The name of the recipe being processed. This is mainly for UI.
        /// </summary>
        public string RecipeName { get; set; }

        /// <summary>
        /// The recipe id is the taskrecipequeue table id that represents the recipe in the database.
        /// </summary>
        public int RecipeId { get; set; }

        /// <summary>
        /// Flag used to notify the UI that the progress isn't a simple 0-100% progress and to show
        /// the indeterminate progress bar.
        /// </summary>
        public bool IsIndeterminate { get; set; }
        #endregion
    }
}
