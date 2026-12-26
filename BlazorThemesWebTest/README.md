# BlazorThemesWebTest — Showcase for BlazorThemes 2.0.0

The showcase website for the [BlazorThemes](https://github.com/Zl23Abdessamed/BlazorThemes) library, rebuilt for **BlazorThemes 2.0.0 on .NET 10** as a standalone Blazor WebAssembly app.

## What changed from the old (1.x) showcase

- **Target framework**: `net9.0` → `net10.0`; package `BlazorThemes` 1.0.0 → **2.0.0** (WASM packages also bumped to 10.0.16).
- **Transitions removed**: all of the old transition API (`SetThemeWithTransitionAsync`, `SetThemeWithRippleAsync`, `ThemeTransitionType`, and the `TransitionType` / `TransitionDuration` / `DisableTransitionOnChange` options) no longer exists in the library, so the transition panels on the Examples page and the transition docs were removed.
- **New in 2.0.0 showcased here**:
  - `--bt-color-*` tokens: the sepia and midnight themes now override the library's built-in tokens (`!important` is required because they are set inline on `<html>`).
  - Runtime custom theme registration: a "neon" theme is registered from code with `AddCustomThemeAsync` using `bt-color-*` keys and can be removed again.
  - Debounced helpers: `DebouncedSetTheme` / `DebouncedToggleTheme` demo panel.
  - Provider callbacks: `OnProviderInitialized`, `OnThemeChanged`, `OnSystemThemeChanged` (the Examples page wires its activity log to them).
  - Anti-flash resolver script (`BlazorThemesThemeResolver.js`) added to `wwwroot/index.html` **before the stylesheets**, with `data-*` attributes kept in sync with the `ThemeOptions` in `App.razor`.
  - Docs page documents Tailwind CSS v4 adapter setup, `--bt-color-*` tokens, scheduling, forced themes and the API reference.
- **Fixed**: Navbar active-link detection (now uses `NavigationManager`), root-relative links (they relied on the GitHub Pages path prefix), the NotFound page navigation, and a proper `NavigationManager.LocationChanged` subscription to close the mobile menu on navigation.

## Run locally

```bash
dotnet run
```

> Note: `wwwroot/index.html` uses the GitHub Pages `<base href>`. For local debugging or another host, change it to `<base href="/" />`.

## Deploy to GitHub Pages

```bash
dotnet publish -c Release -o ./publish
# upload ./publish/wwwroot/** to the gh-pages branch
```

`wwwroot/.nojekyll` is included so GitHub Pages serves the `_framework/` and `_content/` folders.
