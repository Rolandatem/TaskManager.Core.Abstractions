namespace IncStores.TaskManager.Core.Tools.Converters
{
    /// <summary>
    /// An interface used to contain a toolset of converter functions
    /// based on the data type.
    /// </summary>
    public interface IConversions
    {
        /// <summary>
        /// String conversion toolset.
        /// </summary>
        public IStringConverters StringConverters { get; }

        /// <summary>
        /// List conversion toolset.
        /// </summary>
        public IListConverters ListConverters { get; }
    }
}
