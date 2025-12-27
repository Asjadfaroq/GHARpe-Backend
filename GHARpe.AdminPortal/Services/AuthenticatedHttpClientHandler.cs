using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.JSInterop;

namespace GHARpe.AdminPortal.Services;

public class AuthenticatedHttpClientHandler : DelegatingHandler
{
    private readonly IJSRuntime _jsRuntime;

    public AuthenticatedHttpClientHandler(IJSRuntime jsRuntime)
    {
        _jsRuntime = jsRuntime;
    }

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        try
        {
            var token = await _jsRuntime.InvokeAsync<string>("localStorage.getItem", "authToken");
            
            if (!string.IsNullOrEmpty(token))
            {
                request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
            }
        }
        catch (InvalidOperationException ex) when (ex.Message.Contains("JavaScript interop calls cannot be issued"))
        {
            // During SSR, we can't access localStorage, so we'll skip token injection
        }
        catch
        {
            // Silently handle other errors
        }

        return await base.SendAsync(request, cancellationToken);
    }
} 