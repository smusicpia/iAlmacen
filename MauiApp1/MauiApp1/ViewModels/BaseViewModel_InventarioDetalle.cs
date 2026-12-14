using iAlmacen.Models;
using iAlmacen.Services;
using System.ComponentModel;

namespace iAlmacen
{
    public class BaseViewModel_InventarioDetalle : INotifyPropertyChanged
    {
        public IDataStore_InventarioDetalle<Item_InventarioDetalle> DataStore => DependencyService.Get<IDataStore_InventarioDetalle<Item_InventarioDetalle>>() ?? new MockDataStore_InventarioDetalle();
        private bool _isBusy = false;

        public bool IsBusy
        {
            get { return _isBusy; }
            set
            {
                _isBusy = value;
                OnPropertyChanged(nameof(IsBusy));
            }
        }

        private bool _isLoading = false;

        // Carga inicial / bloqueante: muestra el LoadingOverlay (el pull-to-refresh usa IsBusy).
        public bool IsLoading
        {
        	get { return _isLoading; }
        	set
        	{
        		_isLoading = value;
        		OnPropertyChanged(nameof(IsLoading));
        	}
        }

        private string _title = string.Empty;

        public string Title
        {
            get
            {
                return _title;
            }
            set
            {
                _title = value;
                OnPropertyChanged(nameof(Title));
            }
        }

        #region INotifyPropertyChanged

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        #endregion INotifyPropertyChanged
    }
}