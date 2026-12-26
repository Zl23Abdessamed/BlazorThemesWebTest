# Integrations Page: Tailwind CSS and daisyUI

## Goal

Make `/integrations` a complete, responsive Tailwind CSS and daisyUI demonstration whose presentation changes correctly between BlazorThemes light and dark modes.

## Scope

- Limit page changes to `Pages/Integrations.razor` and directly required Tailwind build inputs/styles.
- Keep the existing Tailwind CSS v4 and daisyUI dependencies and integration; do not add Basecoat, FlyonUI, or other component libraries.
- Do not modify Docs, Examples, or other routes.
- Remove the unused Basecoat and FlyonUI Tailwind input stylesheets.

## Theme behavior and page design

- Use Tailwind utilities for the full Integrations page layout, typography, surfaces, controls, examples, and responsive behavior.
- Use light-mode utility classes by default and `dark:` utilities for dark-mode differences. The BlazorThemes adapter maps Tailwind's `dark:` variant to the root `.dark` class, so the Light and Dark controls call the existing theme service and update the whole page.
- Keep this page's theme controls limited to Light and Dark.
- Include a live daisyUI component example. Map daisyUI semantic color variables to BlazorThemes `--bt-color-*` tokens so its components respond to the selected mode.
- Show readable Tailwind/daisyUI examples with statically detectable class names.

## Build and stylesheet behavior

Use the existing Tailwind v4 CLI build path and daisyUI plugin. Ensure the generated stylesheet includes classes used by the Integrations page and is loaded by the application. Keep any changes to the shared build pipeline limited to what is required for this page.

## Validation

- Run the Tailwind CSS build and Blazor project build.
- Verify `/integrations` renders at desktop and mobile widths in both light and dark themes, including the live daisyUI components and theme controls.
- Confirm that only the Tailwind and daisyUI integration remains in scope.
