using BlazorThemes.Services;
using Microsoft.AspNetCore.Components;

namespace BlazorThemesWebTest.Components.Integrations;

/// <summary>Re-renders when BlazorThemes initializes or the theme changes.</summary>
public abstract class ThemeAwareComponent : ComponentBase, IDisposable
{
    [Inject] protected BlazorThemesService Themes { get; set; } = default!;

    protected ThemeState State => Themes.State;
    protected bool Locked => State.ForcedTheme is not null;

    protected override void OnInitialized()
    {
        Themes.OnInitialized += Refresh;
        Themes.OnThemeChanged += Changed;
    }

    private void Changed(ThemeState _) => Refresh();
    private void Refresh() => _ = InvokeAsync(StateHasChanged);

    public void Dispose()
    {
        Themes.OnInitialized -= Refresh;
        Themes.OnThemeChanged -= Changed;
    }
}
