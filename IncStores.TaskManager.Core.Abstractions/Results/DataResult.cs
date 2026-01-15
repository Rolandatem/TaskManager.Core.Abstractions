namespace IncStores.TaskManager.Core.Results
{
    public class DataResult<T> : BaseResult, IResult<T>
	{
		#region "Constructors"
		public DataResult() : base() { }
		public DataResult(T resultData, bool isSuccessful = true, bool isValid = true, string message = "")
			: base(isSuccessful, isValid, message)
		{
			this.ResultData = resultData;
		}
		#endregion

		#region "Public Properties"
		public T ResultData { get; set; }
		#endregion
	}
}
