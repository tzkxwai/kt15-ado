using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Routing;

namespace kt15_blazor_dark.Services;

public sealed class RouteStateService : IDisposable
{
    private readonly NavigationManager _navigationManager;

    public RouteStateService(NavigationManager navigationManager)
    {
        _navigationManager = navigationManager;
        CurrentRoute = ToRelativePath(_navigationManager.Uri);
        _navigationManager.LocationChanged += OnLocationChanged;
    }

    public string CurrentRoute { get; private set; }

    public event Action<string>? RouteChanged;

    private void OnLocationChanged(object? sender, LocationChangedEventArgs e)
    {
        CurrentRoute = ToRelativePath(e.Location);
        Console.WriteLine($"[Route] {CurrentRoute}");
        RouteChanged?.Invoke(CurrentRoute);
    }

    public void NavigateTo(string route)
    {
        _navigationManager.NavigateTo(route);
    }

    private string ToRelativePath(string absoluteUri)
    {
        var relative = _navigationManager.ToBaseRelativePath(absoluteUri);
        return "/" + relative.Trim('/');
    }

    public void Dispose()
    {
        _navigationManager.LocationChanged -= OnLocationChanged;
    }
}
