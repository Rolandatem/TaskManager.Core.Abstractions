namespace IncStores.TaskManager.Core.Results
{
    /// <summary>
    /// An interface used to define the result of a process by separating
    /// its processing and optimistic results.
    /// </summary>
    public interface IResult
	{
		/// <summary>
		/// Identifies if an operation was successful in PROCESSING its logic.
		/// </summary>
		bool IsSuccessful { get; set; }

		/// <summary>
		/// Identifies if an operation is valid based on its OPTIMISTIC logic.
		/// </summary>
		bool IsValid { get; set; }

		/// <summary>
		/// Optional message to return back in the result.
		/// </summary>
		string Message { get; set; }
	}

	/// <summary>
	/// An interface used to define the result of a process by separating
	/// its processing and optimistic rules. This can also contain the
	/// resulting data of the process.
	/// </summary>
	/// <typeparam name="T">The data type of the resulting data.</typeparam>
	public interface IResult<T> : IResult
	{
		/// <summary>
		/// The data to return in the result.
		/// </summary>
		T ResultData { get; set; }
	}
}
