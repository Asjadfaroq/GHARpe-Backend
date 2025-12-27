using Microsoft.JSInterop;

namespace GHARpe.AdminPortal.Services;

public interface IToastService
{
    Task ShowSuccessAsync(string message, string title = "Success");
    Task ShowErrorAsync(string message, string title = "Error");
    Task ShowInfoAsync(string message, string title = "Information");
    Task ShowWarningAsync(string message, string title = "Warning");
    Task ShowAsync(string message, string title = "", string type = "info");
    
    // Synchronous versions
    void ShowSuccess(string message, string title = "Success");
    void ShowError(string message, string title = "Error");
    void ShowInfo(string message, string title = "Information");
    void ShowWarning(string message, string title = "Warning");
}