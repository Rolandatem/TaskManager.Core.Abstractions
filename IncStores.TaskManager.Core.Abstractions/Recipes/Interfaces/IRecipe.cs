using IncStores.TaskManager.Core.Results;
using System.Threading.Tasks;

namespace IncStores.TaskManager.Core.Recipes.Interfaces
{
    /// <summary>
    /// An interface used to define a TaskManager Recipe.
    /// </summary>
    public interface IRecipe
	{
		#region "Identification"
		/// <summary>
		/// The ID of the Recipe, this is the record ID for the TaskRecipeQueueItem
		/// request and is used mainly for reporting and monitoring.
		/// </summary>
		int ID { get; set; }

		/// <summary>
		/// The human-friendly Name of the Recipe, used mainly for reporting and monitoring.
		/// </summary>
		string Name { get; }

		/// <summary>
		/// The Worker number that is processing the requested recipe. This is needed for progress
		/// tracking.
		/// </summary>
		int WorkerNumber { get; set; }
		#endregion

		/// <summary>
		/// The data as passed in by the NVARCHAR(MAX) value from the TaskRecipeQueue sql table record.
		/// </summary>
		string InputData { get; set; }

		/// <summary>
		/// A Task that defines the main function of the IRecipe. This is the only required Process
		/// to define.
		/// </summary>
		/// <returns><see cref="IResult"/></returns>
		Task<IResult> ProcessAsync();

		/// <summary>
		/// A Task that defines processes that run before the main process, I.e setting up data,
		/// instantiating IRecipeTasks's, etc.
		/// </summary>
		/// <returns><see cref="IResult"/></returns>
		Task<IResult> PreProcessAsync();

		/// <summary>
		/// A task that defines processes that run after the main process, I.e. notifications, etc.
		/// </summary>
		/// <returns><see cref="IResult"/></returns>
		Task<IResult> PostProcessAsync();

		/// <summary>
		/// By default this process runs the PreProcessAsync, ProcessAsync, and PostProcessAsync tasks
		/// in order and each if the preceeding one was successful and valid based on the returned
		/// IResult. This will always be run in the TaskManager application and can be overriden.
		/// </summary>
		/// <returns><see cref="IResult"/></returns>
		Task<IResult> RunAsync();
	}
}
