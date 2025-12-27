using Microsoft.JSInterop;

namespace GHARpe.AdminPortal.Services;

public class ToastService : IToastService
{
    private readonly IJSRuntime _jsRuntime;

    public ToastService(IJSRuntime jsRuntime)
    {
        _jsRuntime = jsRuntime;
    }

    public async Task ShowSuccessAsync(string message, string title = "Success")
    {
        await _jsRuntime.InvokeVoidAsync("toastr.success", message, title);
    }

    public async Task ShowErrorAsync(string message, string title = "Error")
    {
        await _jsRuntime.InvokeVoidAsync("toastr.error", message, title);
    }

    public async Task ShowInfoAsync(string message, string title = "Information")
    {
        await _jsRuntime.InvokeVoidAsync("toastr.info", message, title);
    }

    public async Task ShowWarningAsync(string message, string title = "Warning")
    {
        await _jsRuntime.InvokeVoidAsync("toastr.warning", message, title);
    }

    public async Task ShowAsync(string message, string title = "", string type = "info")
    {
        await _jsRuntime.InvokeVoidAsync("toastr." + type.ToLower(), message, title);
    }

    // Synchronous versions
    public void ShowSuccess(string message, string title = "Success")
    {
        _ = ShowSuccessAsync(message, title);
    }

    public void ShowError(string message, string title = "Error")
    {
        _ = ShowErrorAsync(message, title);
    }

    public void ShowInfo(string message, string title = "Information")
    {
        _ = ShowInfoAsync(message, title);
    }

    public void ShowWarning(string message, string title = "Warning")
    {
        _ = ShowWarningAsync(message, title);
    }
}