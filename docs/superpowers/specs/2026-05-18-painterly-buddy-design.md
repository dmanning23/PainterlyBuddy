# PainterlyBuddy Design

**Date:** 2026-05-18  
**Status:** Approved

## Goal

Build PainterlyBuddy — a standalone MonoGame NuGet library that applies a real-time oil-painting post-process effect to the full game scene via a Kuwahara filter with tunable presets and smooth runtime transitions between them.

## Architecture

### PainterlySettings (struct)

Holds all shader parameters. A struct (not a class) so it can be copied cheaply each frame for lerp transitions.

Fields:
- `int KernelRadius` — Kuwahara quadrant radius in pixels (1–8)
- `int Passes` — number of filter passes (1 or 2)
- `float SaturationBoost` — colour richness multiplier (1.0–2.0)
- `float CanvasStrength` — procedural canvas/linen overlay opacity (0.0–1.0)
- `bool Anisotropic` — edge-aware brush direction (DirectX only)

Static presets:
- `Subtle` — KernelRadius=2, Passes=1, SaturationBoost=1.1, CanvasStrength=0.15, Anisotropic=false
- `Classic` — KernelRadius=4, Passes=1, SaturationBoost=1.4, CanvasStrength=0.35, Anisotropic=false
- `Expressive` — KernelRadius=6, Passes=2, SaturationBoost=1.8, CanvasStrength=0.55, Anisotropic=true

`static PainterlySettings Lerp(a, b, t)` — continuous fields interpolate linearly; discrete fields (`Passes`, `Anisotropic`) snap at t=0.5. `t` is clamped to [0, 1].

### PainterlyEffect (class : IDisposable)

Owns two `RenderTarget2D`s (`_capture`, `_pingPong`), a `SpriteBatch`, and the compiled `Effect`. Constructor takes `GraphicsDevice` and `ContentManager` (no LoadContent method).

Public API:
- `PainterlySettings Settings { get; set; }` — swap or lerp each frame freely
- `void BeginCapture()` — redirects rendering into `_capture`; recreates render targets if viewport changed
- `void Apply()` — applies shader (1 or 2 passes), outputs to backbuffer
- `void Dispose()` — releases all GPU resources

Internal:
- `GetEffectiveSettings()` — strips Anisotropic and caps KernelRadius at 4 when `GraphicsProfile == Reach`
- `ApplyPass(source, settings)` — sets shader parameters, draws full-screen quad via SpriteBatch

HUD elements drawn after `Apply()` are unaffected by the filter.

### PainterlyShader.fx

Single-technique HLSL effect. Compiled as `ps_3_0` on OpenGL, `ps_4_0` on DirectX.

Implements:
- **Standard Kuwahara** — 4 overlapping quadrants, selects mean of lowest-variance quadrant
- **Anisotropic Kuwahara** (`#if !OPENGL`) — rotates sample sectors to follow local edge angle via `atan2`
- **Saturation boost** — lerp toward full saturation from luminance
- **Procedural canvas texture** — sin-wave linen weave, tuned for 1080p

Shader parameters: `TexelSize`, `KernelRadius`, `SaturationBoost`, `CanvasStrength`, `Anisotropic`.

## Files

| File | Action |
|------|--------|
| `PainterlyBuddy/PainterlySettings.cs` | Rewrite (class → struct, 5 fields, presets, Lerp) |
| `PainterlyBuddy/PainterlyEffect.cs` | Rewrite (constructor injection, BeginCapture/Apply, 2 RTs) |
| `Content/PainterlyShader.fx` | Create |
| `Content/PainterlyEffect.fx` | Delete (empty placeholder) |
| `PainterlyBuddy/PainterlyBuddy.csproj` | Fix PackageId (`BloomCoPainterlyBuddyponent` → `PainterlyBuddy`) |
| `PainterlyBuddyExample/Game1.cs` | Rewrite (new API, cycle presets Subtle/Classic/Expressive with A) |
| `PainterlyBuddyExample/Content/Content.mgcb` | Update (add PainterlyShader.fx, remove old bloom shaders) |
| `PainterlyBuddyExample/PainterlyBuddyExample.csproj` | Fix ProjectReference path |
| `PainterlyBuddy.Tests/` | Create NUnit project with 9 PainterlySettings tests |
| `README.md` | Rewrite for PainterlyBuddy |

## Testing

NUnit 3 project `PainterlyBuddy.Tests` with `PainterlySettingsTests.cs`:
- Preset value assertions (Subtle, Classic, Expressive)
- Lerp at t=0, t=1, t=0.5
- Lerp snap behaviour for Passes and Anisotropic at t=0.49 vs t=0.5
- Lerp clamp for t<0 and t>1

No unit tests for `PainterlyEffect` — requires a live `GraphicsDevice`. Visual verification via the example project.

## Example Game

`PainterlyBuddyExample/Game1.cs` loads `Braid_screenshot8.jpg` as background, wraps the draw call with `BeginCapture()`/`Apply()`, and cycles Subtle → Classic → Expressive on A key press.

## Constraints

- **OpenGL guard:** `GetEffectiveSettings()` sets `Anisotropic = false` and caps `KernelRadius` at 4 when `GraphicsProfile == Reach`. The OpenGL shader always runs standard Kuwahara (`#if !OPENGL` excludes the anisotropic function at compile time), so setting `Anisotropic = true` on an OpenGL build won't crash — it will simply be ignored. The guard exists to prevent wasted work and to keep callers from relying on anisotropic behaviour that silently disappears. Callers on DesktopGL with `HiDef` profile must set `Anisotropic = false` themselves.
- **Shader deployment:** `Content/PainterlyShader.fx` must be added to each consuming game's `.mgcb` content project. It is not embedded in the NuGet package.
- **Passes=2 cost:** Two-pass mode doubles GPU fillrate. Expressive preset is intended for non-performance-critical scenarios.

## Reference

Detailed task-by-task implementation steps with code: [`docs/painterly-buddy.md`](../painterly-buddy.md)
