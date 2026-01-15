using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace IncStores.TaskManager.Core.ViewModels
{
    /// <summary>
    /// An inheritable class used by WPF for notifiable classes.
    /// </summary>
    public abstract class NotifiableClass : INotifyPropertyChanged
    {
        #region "Events"
        /// <summary>
        /// The INotifyPropertChanged event.
        /// </summary>
        public event PropertyChangedEventHandler PropertyChanged;

        /// <summary>
        /// The call to raise the PropertyChanged event.
        /// </summary>
        /// <param name="propertyName"></param>
        public void RaisePropertyChanged([CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
        #endregion
    }
}
