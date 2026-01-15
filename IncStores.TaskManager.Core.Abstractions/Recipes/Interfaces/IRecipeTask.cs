using IncStores.TaskManager.Core.Results;
using System;
using System.Threading.Tasks;

namespace IncStores.TaskManager.Core.Recipes
{
    /// <summary>
    /// An interface used to define a TaskManager Task that does not return
    /// data back to the IRecipe.
    /// </summary>
    public interface IRecipeTask
	{
		#region "Identification"
		/// <summary>
		/// Generated ID for the Recipe Task, used mainly for reporting and monitoring.
		/// </summary>
		Guid ID { get; set; }

		/// <summary>
		/// ID for the Recipe parent, used mainly for reporting and monitoring.
		/// </summary>
		int RecipeID { get; set; }

		/// <summary>
		/// Generated name used for reporing and monitoring (a concatenation of the
		/// parent Recipe ID and this Task's ID. This can be overriden to a custom name.
		/// </summary>
		string Name { get; }
		#endregion

		//IServiceProvider ServiceProvider { get; set; }

		/// <summary>
		/// A Task that defines the main function of the IRecipeTask. This is the only
		/// required process to define.
		/// </summary>
		/// <returns><see cref="IResult"/></returns>
		Task<IResult> ProcessAsync();

		/// <summary>
		/// A Task that defines processes that run before the main process, i.e setting
		/// up data, etc.
		/// </summary>
		/// <returns><see cref="IResult"/></returns>
		Task<IResult> PreProcessAsync();

		/// <summary>
		/// A Task that defines processes that run after the main process, I.e.
		/// notifications, etc.
		/// </summary>
		/// <returns><see cref="IResult"/></returns>
		Task<IResult> PostProcessAsync();

		/// <summary>
		/// By default this process runs the PreProcessAsync, ProcessAsync, and PostProcessAsync
		/// tasks in order and eac if the preceeding one was successul and valid based on the 
		/// returned IResult.
		/// </summary>
		/// <returns><see cref="IResult"/></returns>
		Task<IResult> RunAsync();
	}

	/// <summary>
	/// An interface used to define a TaskManager Task that accepts input data.
	/// </summary>
	/// <typeparam name="TIn">The data type of the InputData passed into the IRecipeTask.</typeparam>
	public interface IRecipeTask<in TIn> : IRecipeTask
	{
		/// <summary>
		/// Gets or Sets the Data used within the IRecipeTask.
		/// </summary>
		TIn InputData { set; }
	}

	/// <summary>
	/// An interface used to define a TaskManager Task that accepts input data, and has output data.
	/// </summary>
	/// <typeparam name="TIn">The data type of the InputData passed int the IRecipeTask.</typeparam>
	/// <typeparam name="TOut">The data type of the returned in the IResult&lt;T>.</typeparam>
	public interface IRecipeTask<in TIn, TOut> : IRecipeTask<TIn>
	{
		/// <summary>
		/// A Task that defines processes that run before the main process, I.e. setting 
		/// up data, etc, and returns data.
		/// </summary>
		/// <typeparam name="TOut">The data type of the resulting value to be available in the IResult.</typeparam>
		/// <returns><see cref="IResult{T}"/></returns>
		Task<IResult<TOut>> PreProcessDataAsync();

		/// <summary>
		/// A Task the defines the main function of the IRecipe and returns data.
		/// </summary>
		/// <typeparam name="TOut">The data type of the resulting value to be available in the IResult.</typeparam>
		/// <returns><see cref="IResult{T}"/></returns>
		Task<IResult<TOut>> ProcessDataAsync();

		/// <summary>
		/// A Task that defines processes that run after the main process, i.e. notification,
		/// etc, and returns data.
		/// </summary>
		/// <typeparam name="TOut">The data type of the resulting value to be available in the IResult.</typeparam>
		/// <returns><see cref="IResult{T}"/></returns>
		Task<IResult<TOut>> PostProcessDataAsync();

		/// <summary>
		/// A overridable method that can be used to selectively decide which processing
		/// tasks are to be run with a single call. When used the return type should
		/// be the final value to be passed back to the IRecipe via IResult.
		/// </summary>
		/// <typeparam name="TOut">The data type of the resulting value to be available in the IResult*lt;T>.</typeparam>
		/// <returns><see cref="IResult{T}"/></returns>
		Task<IResult<TOut>> RunDataAsync();
	}
}
