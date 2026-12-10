using System;
using System.Windows.Input;
using CommunityToolkit.Mvvm.ComponentModel;

namespace Enclave.ViewModels;

public partial class WorkspacePanelViewModel : ViewModelBase
{
    public string ModuleId { get; }
    public string Title { get; }
    public ViewModelBase ModuleContent { get; }
    public ICommand CloseCommand { get; }

    [ObservableProperty]
    public partial double X { get; set; } 

    [ObservableProperty]
    public partial double Y { get; set; } 

    [ObservableProperty]
    public partial double Width { get; set; } = 400;

    [ObservableProperty]
    public partial double Height { get; set; } = 100;

    public double MinimumWidth => 120;
    public double MinimumHeight => 60;

    public WorkspacePanelViewModel(
        string moduleId,
        string title,
        ViewModelBase moduleContent,
        ICommand closeCommand)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(moduleId);
        ArgumentException.ThrowIfNullOrWhiteSpace(title);
        ArgumentNullException.ThrowIfNull(moduleContent);
        ArgumentNullException.ThrowIfNull(closeCommand);

        ModuleId = moduleId;
        Title = title;
        ModuleContent = moduleContent;
        CloseCommand = closeCommand;
    }
}

