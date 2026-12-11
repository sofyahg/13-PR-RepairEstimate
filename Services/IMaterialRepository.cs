using System.Collections.ObjectModel;
using System.ComponentModel;
using RepairEstimate.Models;

namespace RepairEstimate.Services;

public interface IMaterialRepository : INotifyPropertyChanged
{
    ReadOnlyObservableCollection<MaterialItem> Materials { get; }
    bool IsBusy { get; set; }
    bool IsLoaded { get; }
    Task LoadAsync();
    Task SaveAsync(MaterialItem material);
    Task DeleteAsync(MaterialItem material);
}
