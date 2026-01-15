using IncStores.TaskManager.Core.Events.Models;
using System;
using System.Threading.Tasks;

namespace IncStores.TaskManager.Core.Events
{
    /// <summary>
    /// Event mediator class that contains the event and event handler that can be used by both the
    /// subscriber and the publisher.
    /// </summary>
    public class HeartbeatMediator
    {
        #region "Event Handlers"
        /// <summary>
        /// Event raised when the recipe is loaded.
        /// </summary>
        public event EventHandler<HeartbeatRegisterRecipeEventArgs> HeartbeatRegisterRecipeEvent;

        /// <summary>
        /// Event raised when the recipe updates it's progress.
        /// </summary>
        public event EventHandler<HeartbeatRecipeProgressUpdateEventArgs> HeartbeatRecipeProgressUpdateEvent;

        /// <summary>
        /// Event raised when a recipe has completed it's process.
        /// </summary>
        public event EventHandler<HeartbeatRecipeProgressCompleteEventArgs> HeartbeatRecipeProgressCompleteEvent;

        /// <summary>
        /// Event raised when the task is loaded.
        /// </summary>
        public event EventHandler<HeartbeatRegisterTaskEventArgs> HeartbeatRegisterTaskEvent;

        /// <summary>
        /// Event raised when the task updates it's progress.
        /// </summary>
        public event EventHandler<HeartbeatTaskProgressUpdateEventArgs> HeartbeatTaskProgressUpdateEvent;
        #endregion

        #region "Event Callers"
        /// <summary>
        /// Method used by publisher to notify that a recipe has been loaded for processing.
        /// </summary>
        /// <param name="workerNumber"><see cref="HeartbeatRegisterRecipeEventArgs.WorkerNumber"/></param>
        /// <param name="recipeName"><see cref="HeartbeatRegisterRecipeEventArgs.RecipeName"/></param>
        /// <param name="recipeId"><see cref="HeartbeatRegisterRecipeEventArgs.RecipeId"/></param>
        /// <param name="isIndeterminate"><see cref="HeartbeatRegisterRecipeEventArgs.IsIndeterminate"/></param>
        /// <returns></returns>
        public Task RaiseRegisterRecipeAsync(int workerNumber, string recipeName, int recipeId, bool isIndeterminate = false)
        {
            HeartbeatRegisterRecipeEventArgs e = new HeartbeatRegisterRecipeEventArgs(
                workerNumber,
                recipeName,
                recipeId,
                isIndeterminate);

            HeartbeatRegisterRecipeEvent?.Invoke(this, e);
            return Task.CompletedTask;
        }

        /// <summary>
        /// <see cref="HeartbeatMediator.RaiseRegisterRecipeAsync(int, string, int, bool)"/>
        /// </summary>
        /// <param name="e">Pre-filled event args for the event.</param>
        /// <returns></returns>
        public Task RaiseRegisterRecipeAsync(HeartbeatRegisterRecipeEventArgs e)
        {
            HeartbeatRegisterRecipeEvent?.Invoke(this, e);
            return Task.CompletedTask;
        }

        /// <summary>
        /// Method used by the publisher to publish a recipe's progress status.
        /// </summary>
        /// <param name="workerNumber"><see cref="HeartbeatRecipeProgressUpdateEventArgs.WorkerNumber"/></param>
        /// <param name="recipeId"><see cref="HeartbeatRecipeProgressUpdateEventArgs.RecipeId"/></param>
        /// <param name="progress"><see cref="HeartbeatRecipeProgressUpdateEventArgs.Progress"/></param>
        public Task RaiseRecipeProgressUpdateAsync(int workerNumber, int recipeId, int progress)
        {
            HeartbeatRecipeProgressUpdateEventArgs e = new HeartbeatRecipeProgressUpdateEventArgs(
                workerNumber,
                recipeId,
                progress);

            HeartbeatRecipeProgressUpdateEvent?.Invoke(this, e);

            return Task.CompletedTask;
        }

        /// <summary>
        /// <see cref="HeartbeatMediator.RaiseRecipeProgressUpdateAsync(int, int, int)"/>
        /// </summary>
        /// <param name="e">Pre-filled event args for the event.</param>
        /// <returns></returns>
        public Task RaiseRecipeProgressUpdateAsync(HeartbeatRecipeProgressUpdateEventArgs e)
        {
            HeartbeatRecipeProgressUpdateEvent?.Invoke(this, e);
            return Task.CompletedTask;
        }

        /// <summary>
        /// Method used by the publisher to notify that the recipe has completed processing.
        /// </summary>
        /// <param name="workerNumber"><see cref="HeartbeatRecipeProgressCompleteEventArgs.WorkerNumber"/></param>
        /// <returns></returns>
        public Task RaiseRecipeProgressCompleteAsync(int workerNumber)
        {
            HeartbeatRecipeProgressCompleteEventArgs e = new HeartbeatRecipeProgressCompleteEventArgs(
                workerNumber);

            HeartbeatRecipeProgressCompleteEvent?.Invoke(this, e);
            return Task.CompletedTask;
        }

        /// <summary>
        /// <see cref="HeartbeatMediator.RaiseRecipeProgressCompleteAsync(int)"/>
        /// </summary>
        /// <param name="e">Pre-filled event args for the event.</param>
        /// <returns></returns>
        public Task RaiseRecipeProgressCompleteAsync(HeartbeatRecipeProgressCompleteEventArgs e)
        {
            HeartbeatRecipeProgressCompleteEvent?.Invoke(this, e);
            return Task.CompletedTask;
        }

        /// <summary>
        /// Method used by the publisher to notify that a task has been loaded for processing.
        /// </summary>
        /// <param name="recipeId"><see cref="HeartbeatRegisterTaskEventArgs.RecipeId"/></param>
        /// <param name="taskName"><see cref="HeartbeatRegisterTaskEventArgs.TaskName"/></param>
        /// <param name="taskId"><see cref="HeartbeatRegisterTaskEventArgs.TaskId"/></param>
        /// <param name="isIndeterminate"><see cref="HeartbeatRegisterTaskEventArgs.IsIndeterminate"/></param>
        /// <returns></returns>
        public Task RaiseRegisterTaskAsync(int recipeId, string taskName, Guid taskId, bool isIndeterminate = false)
        {
            HeartbeatRegisterTaskEventArgs e = new HeartbeatRegisterTaskEventArgs()
            {
                RecipeId = recipeId,
                TaskName = taskName,
                TaskId = taskId,
                IsIndeterminate = isIndeterminate
            };

            HeartbeatRegisterTaskEvent?.Invoke(this, e);
            return Task.CompletedTask;
        }

        /// <summary>
        /// <see cref="HeartbeatMediator.RaiseRegisterTaskAsync(int, string, Guid, bool)"/>
        /// </summary>
        /// <param name="e">Pre-filled event args for the event.</param>
        /// <returns></returns>
        public Task RaiseRegisterTaskAsync(HeartbeatRegisterTaskEventArgs e)
        {
            HeartbeatRegisterTaskEvent?.Invoke(this, e);
            return Task.CompletedTask;
        }

        /// <summary>
        /// Method used by the publisher to publish a task's progress status.
        /// </summary>
        /// <param name="recipeId"><see cref="HeartbeatTaskProgressUpdateEventArgs.RecipeId"/></param>
        /// <param name="taskId"><see cref="HeartbeatTaskProgressUpdateEventArgs.TaskId"/></param>
        /// <param name="progress"><see cref="HeartbeatTaskProgressUpdateEventArgs.Progress"/></param>
        /// <returns></returns>
        public Task RaiseTaskProgressUpdateAsync(int recipeId, Guid taskId, int progress)
        {
            HeartbeatTaskProgressUpdateEventArgs e = new HeartbeatTaskProgressUpdateEventArgs()
            {
                RecipeId = recipeId,
                TaskId = taskId,
                Progress = progress
            };
            HeartbeatTaskProgressUpdateEvent?.Invoke(this, e);
            return Task.CompletedTask;
        }

        /// <summary>
        /// <see cref="HeartbeatMediator.RaiseTaskProgressUpdateAsync(int, Guid, int)"/>
        /// </summary>
        /// <param name="e">Pre-filled event args for event.</param>
        /// <returns></returns>
        public Task RaiseTaskProgressUpdateAsync(HeartbeatTaskProgressUpdateEventArgs e)
        {
            HeartbeatTaskProgressUpdateEvent?.Invoke(this, e);
            return Task.CompletedTask;
        }
        #endregion
    }
}
