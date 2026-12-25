# BlazorThemes Visual Refresh Design

## Goal

Make the BlazorThemes showcase readable and visually cohesive across its themes, remove decorative icons, and replace the Docs page's white Bootstrap panels with a polished, theme-aware documentation layout.

## Scope

- Keep the current theme options (`light`, `dark`, `auto`, `sepia`, and `midnight`), provider behavior, theme controls, and page content.
- Improve token-based foreground, background, surface, border, and accent styling for built-in and runtime-registered themes.
- Restyle Docs with a clear intro, responsive section navigation, readable content surfaces, tables, and code samples.
- Align Home, Examples, Navbar, Footer, NotFound, and the initial loading UI with the shared palette.
- Remove decorative SVGs and emoji throughout the UI, retaining the BlazorThemes logo and GitHub mark. Keep controls understandable through text labels.

## Design and implementation

The BlazorThemes provider remains the source of truth for the selected and resolved theme. No theme API, persistence, scheduling, or navigation behavior changes. Site styles will consume the active `data-theme` and the library's `--bt-color-*` tokens, with appropriate defaults for themes that do not define site-specific values. Theme-specific values must preserve readable foreground/background contrast; colored hero surfaces must not rely on a foreground color that is only legible on another theme.

Docs will use page-specific classes rather than Bootstrap's default white `.card` surface. The layout will emphasize a strong page heading and version, a responsive section index, clear heading hierarchy, and distinct theme-aware surfaces for prose, tables, and code. Existing documentation text and examples remain intact.

The other public surfaces will share the same palette and text-first controls. Removing icons is presentation-only: remove decorative graphics and emoji without removing labels, actions, or status information. The logo and GitHub mark are the only retained icon-like graphics.

## Validation

- Build the Blazor WebAssembly project.
- Inspect the Home, Examples, and Docs layouts in light, dark, sepia, and midnight themes, plus `auto` under both system color schemes.
- Check Docs text, inline code, code blocks, and tables for legibility; verify its section navigation and layouts at mobile and desktop widths.
- Confirm the theme controls, scheduling/custom-theme interactions, navigation, and GitHub links still work.
