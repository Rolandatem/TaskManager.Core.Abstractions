using System;
using System.Threading.Tasks;

namespace IncStores.TaskManager.Core.Tools
{
    /// <summary>
    /// An interface defining the functions of the TaskManager HeartBeat Monitor.
    /// </summary>
    public interface IHeartBeat
    {
        /// <summary>
        /// A Task that starts the recording of a TaskManager Recipe progress.
        /// </summary>
        /// <param name="name">The name to be displayed for the recipe.</param>
        /// <param name="recipeId">The ID of the recipe to start progress for.</param>
        /// <returns></returns>
        Task StartRecipeAsync(string name, int recipeId);

        /// <summary>
        /// A Task that ends the recording of a TaskManager Recipe progress.
        /// </summary>
        /// <param name="recipeId">The ID of the recipe to end progress for</param>
        /// <returns></returns>
        Task EndRecipeAsync(int recipeId);

        /// <summary>
        /// A Task that starts the recording of a TaskManager Recipe Task progress.
        /// </summary>
        /// <param name="name">The name to be displayed for the recipe task.</param>
        /// <param name="taskId">The ID of the recipe task to start progress for.</param>
        /// <param name="recipeId">The ID of the recipe that the task belongs to.</param>
        /// <returns></returns>
        Task StartTaskAsync(string name, Guid taskId, int recipeId);

        /// <summary>
        /// A Task that ends the recording of a TaskManager Recipe Task progress.
        /// </summary>
        /// <param name="recipeId">The ID of the recipe that the task belongs to.</param>
        /// <param name="taskId">The ID of the recipe task to end progress for.</param>
        /// <returns></returns>
        Task EndTaskAsync(int recipeId, Guid taskId);

        /// <summary>
        /// A Task that updates the progress of a TaskManager Recipe Task.
        /// </summary>
        /// <param name="recipeId">The ID of the recipe that the task belongs to.</param>
        /// <param name="taskId">The ID of the recipe task to update the progress for.</param>
        /// <param name="newProgress">The new progress percentage value as a while number
        /// between 0 and 100.</param>
        /// <returns></returns>
        Task UpdateProgressAsync(int recipeId, Guid taskId, int newProgress);
    }
}
