using IncStores.TaskManager.Core.ViewModels;

namespace IncStores.TaskManager.Core.Models
{
    /// <summary>
    /// Wrapper class for primitive types when a default constructor is needed.
    /// I.e. DataGrid add row initiator, etc.
    /// </summary>
    /// <typeparam name="T">The type to wrap, most sensibly a primitive type.</typeparam>
    public class PrimitiveWrapper<T> : NotifiableClass
    {
        #region "Constructors"
        /// <summary>
        /// Default constructor.
        /// </summary>
        public PrimitiveWrapper() { }

        /// <summary>
        /// Constructor that can initialize the Value property and automatically
        /// sets the OriginalValue property that can be used for identifying changes.
        /// </summary>
        /// <param name="value">The original value of the wrapped primitive type.</param>
        public PrimitiveWrapper(T value)
        {
            this.Value = value;
            this.OriginalValue = value;
        }
        #endregion

        #region "Public Properties"
        private T _value = default;
        /// <summary>
        /// The value of the primitive type stored.
        /// </summary>
        public T Value
        {
            get => _value;
            set
            {
                _value = value;
                RaisePropertyChanged();
            }
        }

        private T _originalValue = default;
        /// <summary>
        /// This is meant to contain the original value of the wrapped primitive type
        /// stored, however can be changed as needed.
        /// </summary>
        public T OriginalValue
        {
            get => _originalValue;
            set
            {
                _originalValue = value;
                RaisePropertyChanged();
            }
        }
        #endregion
    }
}
