using System.Collections.Generic;
using System.Data;

namespace IncStores.TaskManager.Core.Tools.Converters
{
    /// <summary>
    /// An interface containing List data type conversion tools.
    /// </summary>
    public interface IListConverters
    {
        /// <summary>
        /// Converts a List to a DataTable.
        /// </summary>
        /// <typeparam name="T">The data type of the list.</typeparam>
        /// <param name="list">The list to convert into a DataTable.</param>
        /// <param name="tableName">Optional name of the DataTable.TableName, default: null.</param>
        /// <returns></returns>
        public DataTable ConvertToDataTable<T>(List<T> list, string tableName = null);
    }
}
