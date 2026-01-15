using System.Collections.Generic;

namespace IncStores.TaskManager.Core.Tools.Converters
{
    /// <summary>
    /// An iterface containing String data type conversion tools.
    /// </summary>
    public interface IStringConverters
    {
        /// <summary>
        /// Converts a delimited string of enum Int values to a List of enum values.
        /// </summary>
        /// <typeparam name="T">The enum data type of the list.</typeparam>
        /// <param name="compactEnumString">The delimited string of values.</param>
        /// <param name="separator">The delimiter of the string, default: ,(comma)</param>
        /// <returns>Returns a List of enum values based off the delimited string.</returns>
        public List<T> ConvertDelimitedStringOfIntValuesToEnumList<T>(string compactEnumString, string separator = ",");

        /// <summary>
        /// Converts a delimited string of enum String values to a List of enum values.
        /// </summary>
        /// <typeparam name="T">The enum data type of the list.</typeparam>
        /// <param name="compactEnumString">The delimited string of values.</param>
        /// <param name="separator">The delimiter of the string, default: ,(comma)</param>
        /// <returns>Returns a List of enum values based off the delimited string.</returns>
        public List<T> ConvertDelimitedStringOfStringValuesToEnumList<T>(string compactEnumString, string separator = ",")
            where T : struct;
    }
}
