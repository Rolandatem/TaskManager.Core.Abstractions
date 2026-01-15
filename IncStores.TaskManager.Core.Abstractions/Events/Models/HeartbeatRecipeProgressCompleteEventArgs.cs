using System;

namespace IncStores.TaskManager.Core.Events.Models
{
    /// <summary>
    /// Event args used with the HeartbeatProgressCompleteEvent in the HeartbeatMediator.
    /// </summary>
    public class HeartbeatRecipeProgressCompleteEventArgs : EventArgs
    {
        #region "Constructors"
        /// <summary>
        /// Basic parameterless constructor.
        /// </summary>
        public HeartbeatRecipeProgressCompleteEventArgs() { }

        /// <summary>
        /// Easy arg set constructor.
        /// </summary>
        /// <param name="workerNumber"><see cref="HeartbeatRecipeProgressCompleteEventArgs.WorkerNumber"/></param>
        public HeartbeatRecipeProgressCompleteEventArgs(int workerNumber)
        {
            this.WorkerNumber = workerNumber;
        }
        #endregion

        #region "Event Arg Properties"
        /// <summary>
        /// The worker number that is handling this recipe.
        /// </summary>
        public int WorkerNumber { get; set; }
        #endregion
    }
}
