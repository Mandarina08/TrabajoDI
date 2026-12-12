using CommunityToolkit.Mvvm.ComponentModel;
using Material.Icons;
using SukiUI.Dialogs;

namespace AplicacionKarting.ViewModels;

public abstract class ViewModelBase : ObservableObject
{
    public string Titulo { get; set; }
    public MaterialIconKind Icono { get; set; }
    public ISukiDialogManager _dialogManager { get; set; } = new SukiDialogManager();
}