using IncStores.TaskManager.Core.Results;
using System;
using System.Threading.Tasks;

namespace IncStores.TaskManager.Core.Recipes
{
    public abstract class BaseRecipeTask : IRecipeTask
	{
		#region "Constructor"
		public BaseRecipeTask() { this.ID = Guid.NewGuid(); }
		#endregion

		#region "IRecipeTask"

		#region "Identification"
		public Guid ID { get; set; }
		public int RecipeID { get; set; }
		public virtual string Name { get; } = String.Empty;
		#endregion

		//public IServiceProvider ServiceProvider { get; set; }

		public virtual async Task<IResult> PreProcessAsync() => await Task.FromResult(new BasicResult());
		public virtual async Task<IResult> PostProcessAsync() => await Task.FromResult(new BasicResult());
		public virtual async Task<IResult> ProcessAsync() => await Task.FromResult(new BasicResult());
		public virtual async Task<IResult> RunAsync()
		{
			IResult success = await PreProcessAsync();
			if (success.IsSuccessful && success.IsValid) { success = await ProcessAsync(); }
			if (success.IsSuccessful && success.IsValid) { success = await PostProcessAsync(); }

			return success;
		}
		#endregion
	}

	public abstract class BaseRecipeTask<TIn> : BaseRecipeTask, IRecipeTask<TIn>
	{
		#region "IRecipeTask<T>"
		public TIn InputData { get; set; }
		#endregion
	}

	public abstract class BaseRecipeTask<TIn, TOut> : BaseRecipeTask<TIn>, IRecipeTask<TIn, TOut>
	{
		public virtual async Task<IResult<TOut>> PreProcessDataAsync() => await Task.FromResult(new DataResult<TOut>(default));
		public virtual async Task<IResult<TOut>> ProcessDataAsync() => await Task.FromResult(new DataResult<TOut>(default));
		public virtual async Task<IResult<TOut>> PostProcessDataAsync() => await Task.FromResult(new DataResult<TOut>(default));
		public virtual async Task<IResult<TOut>> RunDataAsync() => await Task.FromResult(new DataResult<TOut>(default));
	}
}
