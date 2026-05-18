# PainterlyBuddy

Add a real-time oil-painting post-process effect to MonoGame projects via a Kuwahara filter.

## How to use

1. **Add the NuGet package** to your game project.

2. **Add the shader** — copy `Content/PainterlyShader.fx` (from this repo) into your game's content folder and add it to your `.mgcb` content project:

    ```
    #begin PainterlyShader.fx
    /importer:EffectImporter
    /processor:EffectProcessor
    /processorParam:DebugMode=Auto
    /build:PainterlyShader.fx
    ```

3. **Initialize** in `LoadContent`:

    ```csharp
    _painterly = new PainterlyEffect(GraphicsDevice, Content);
    _painterly.Settings = PainterlySettings.Classic;
    ```

4. **Wrap your draw calls** in `Draw`:

    ```csharp
    _painterly.BeginCapture();

    spriteBatch.Begin();
    // ...draw your scene...
    spriteBatch.End();

    _painterly.Apply();

    // HUD draws here are unaffected by the filter
    ```

5. **Choose a preset or tune your own:**

    ```csharp
    _painterly.Settings = PainterlySettings.Subtle;      // KernelRadius=2, 1 pass
    _painterly.Settings = PainterlySettings.Classic;     // KernelRadius=4, 1 pass
    _painterly.Settings = PainterlySettings.Expressive;  // KernelRadius=6, 2 passes, anisotropic

    // Smooth runtime transition between presets
    _painterly.Settings = PainterlySettings.Lerp(
        PainterlySettings.Subtle,
        PainterlySettings.Expressive,
        t);  // t in [0, 1]
    ```

6. **Dispose** when done:

    ```csharp
    _painterly.Dispose();
    ```

## PainterlySettings fields

| Field | Type | Description |
|-------|------|-------------|
| `KernelRadius` | `int` | Kuwahara quadrant radius in pixels (1–8). Higher = more painted. |
| `Passes` | `int` | Number of filter passes (1 or 2). Two passes compounds the effect. |
| `SaturationBoost` | `float` | Colour richness multiplier (1.0–2.0). |
| `CanvasStrength` | `float` | Procedural canvas/linen overlay opacity (0.0–1.0). |
| `Anisotropic` | `bool` | Edge-aware brush direction (DirectX / HiDef only). |

## Notes

- `Anisotropic = true` is automatically stripped on OpenGL (Reach profile) — brush strokes fall back to axis-aligned Kuwahara with no crash.
- `PainterlyShader.fx` must be added to each consuming game's content pipeline. It is not embedded in the NuGet package.
- HUD elements drawn after `Apply()` are unaffected by the filter.
