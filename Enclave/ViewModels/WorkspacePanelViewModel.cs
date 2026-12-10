using System;
using System.Windows.Input;

namespace Enclave.ViewModels;

public partial class WorkspacePanelViewModel : ViewModelBase
{
    public string ModuleId { get; }
    public string Title { get; }
    public ViewModelBase ModuleContent { get; }
    public ICommand CloseCommand { get; }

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

