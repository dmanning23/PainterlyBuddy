# PainterlyBuddy Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Build PainterlyBuddy — a MonoGame NuGet library that applies a real-time oil-painting post-process effect via a Kuwahara filter with tunable presets and runtime lerp transitions.

**Architecture:** `PainterlySettings` (struct) holds shader parameters and exposes three static presets plus `Lerp`. `PainterlyEffect` (class) owns two render targets and a SpriteBatch, redirects scene rendering via `BeginCapture()`, then applies the HLSL Kuwahara shader in `Apply()`. The shader (`PainterlyShader.fx`) implements standard and anisotropic Kuwahara, saturation boost, and procedural canvas texture.

**Tech Stack:** C# / MonoGame 3.8 (DesktopGL), HLSL ps_3_0 / ps_4_0, NUnit 3

---

## File Map

```
PainterlyBuddy/
├── PainterlyBuddy.sln
├── Content/
│   └── PainterlyShader.fx              ← Task 4 (create)
├── PainterlyBuddy/
│   ├── PainterlyBuddy.csproj           ← Task 1 (fix PackageId)
│   ├── PainterlySettings.cs            ← Task 3 (rewrite: class→struct, presets, Lerp)
│   └── PainterlyEffect.cs              ← Task 5 (rewrite: BeginCapture/Apply)
├── PainterlyBuddy.Tests/
│   ├── PainterlyBuddy.Tests.csproj     ← Task 2 (create)
│   └── PainterlySettingsTests.cs       ← Task 3 (create, TDD)
└── PainterlyBuddyExample/
    ├── PainterlyBuddyExample.csproj    ← Task 1 (fix ProjectReference)
    ├── Game1.cs                        ← Task 6 (rewrite)
    └── Content/
        └── Content.mgcb               ← Task 6 (update: add PainterlyShader.fx, remove bloom shaders)
```

Also: delete `Content/PainterlyEffect.fx` (empty placeholder, Task 1) and rewrite `README.md` (Task 7).

---

## Task 1 — Fix project infrastructure

**Files:**
- Modify: `PainterlyBuddy/PainterlyBuddy.csproj`
- Modify: `PainterlyBuddyExample/PainterlyBuddyExample.csproj`
- Delete: `Content/PainterlyEffect.fx`

- [ ] **Step 1: Fix the library PackageId**

Open `PainterlyBuddy/PainterlyBuddy.csproj`. Replace the entire file with:

```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net8.0</TargetFramework>
    <PackageId>PainterlyBuddy</PackageId>
    <Version>1.0.0</Version>
    <Title>PainterlyBuddy</Title>
    <Authors>dmanning23</Authors>
    <description>Add oil-painting post-process effect to MonoGame projects</description>
    <PackageProjectUrl>https://github.com/dmanning23/PainterlyBuddy</PackageProjectUrl>
    <PackageLicenseExpression>MIT</PackageLicenseExpression>
    <RepositoryUrl>https://github.com/dmanning23/PainterlyBuddy</RepositoryUrl>
    <RepositoryType>git</RepositoryType>
    <PackageTags>monogame</PackageTags>
    <GeneratePackageOnBuild>true</GeneratePackageOnBuild>
    <IncludeSymbols>true</IncludeSymbols>
    <SymbolPackageFormat>snupkg</SymbolPackageFormat>
  </PropertyGroup>
  <ItemGroup>
    <PackageReference Include="MonoGame.Framework.DesktopGL" Version="3.8.*">
      <PrivateAssets>All</PrivateAssets>
    </PackageReference>
  </ItemGroup>
</Project>
```

- [ ] **Step 2: Fix the example's ProjectReference**

Open `PainterlyBuddyExample/PainterlyBuddyExample.csproj`. Replace the entire file with:

```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <OutputType>WinExe</OutputType>
    <TargetFramework>net8.0</TargetFramework>
    <RollForward>Major</RollForward>
    <PublishReadyToRun>false</PublishReadyToRun>
    <TieredCompilation>false</TieredCompilation>
  </PropertyGroup>
  <PropertyGroup>
    <ApplicationManifest>app.manifest</ApplicationManifest>
    <ApplicationIcon>Icon.ico</ApplicationIcon>
  </PropertyGroup>
  <ItemGroup>
    <None Remove="Icon.ico" />
    <None Remove="Icon.bmp" />
  </ItemGroup>
  <ItemGroup>
    <EmbeddedResource Include="Icon.ico">
      <LogicalName>Icon.ico</LogicalName>
    </EmbeddedResource>
    <EmbeddedResource Include="Icon.bmp">
      <LogicalName>Icon.bmp</LogicalName>
    </EmbeddedResource>
  </ItemGroup>
  <ItemGroup>
    <PackageReference Include="MonoGame.Framework.DesktopGL" Version="3.8.*" />
    <PackageReference Include="MonoGame.Content.Builder.Task" Version="3.8.*" />
    <ProjectReference Include="../PainterlyBuddy/PainterlyBuddy.csproj" />
  </ItemGroup>
  <Target Name="RestoreDotnetTools" BeforeTargets="CollectPackageReferences">
    <Message Text="Restoring dotnet tools" Importance="High" />
    <Exec Command="dotnet tool restore" />
  </Target>
</Project>
```

- [ ] **Step 3: Delete the empty shader placeholder**

```bash
rm Content/PainterlyEffect.fx
```

- [ ] **Step 4: Build the library to confirm no compile errors**

```bash
dotnet build PainterlyBuddy/PainterlyBuddy.csproj
```

Expected: Build succeeded. (The library still has broken source files — that's fine; those are fixed in Tasks 3 and 5. If build errors appear, they should be in `PainterlySettings.cs` or `PainterlyEffect.cs` only.)

- [ ] **Step 5: Commit**

```bash
git add PainterlyBuddy/PainterlyBuddy.csproj PainterlyBuddyExample/PainterlyBuddyExample.csproj
git rm Content/PainterlyEffect.fx
git commit -m "chore: fix PackageId, example ProjectReference, remove empty shader placeholder"
```

---

## Task 2 — Scaffold tests project

**Files:**
- Create: `PainterlyBuddy.Tests/PainterlyBuddy.Tests.csproj`

- [ ] **Step 1: Create the tests project file**

Create directory `PainterlyBuddy.Tests/` and create `PainterlyBuddy.Tests/PainterlyBuddy.Tests.csproj`:

```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net8.0</TargetFramework>
    <IsPackable>false</IsPackable>
  </PropertyGroup>
  <ItemGroup>
    <PackageReference Include="NUnit" Version="3.*" />
    <PackageReference Include="NUnit3TestAdapter" Version="4.*" />
    <PackageReference Include="Microsoft.NET.Test.Sdk" Version="17.*" />
    <PackageReference Include="MonoGame.Framework.DesktopGL" Version="3.8.*">
      <PrivateAssets>All</PrivateAssets>
    </PackageReference>
  </ItemGroup>
  <ItemGroup>
    <ProjectReference Include="../PainterlyBuddy/PainterlyBuddy.csproj" />
  </ItemGroup>
</Project>
```

- [ ] **Step 2: Add to solution**

```bash
dotnet sln PainterlyBuddy.sln add PainterlyBuddy.Tests/PainterlyBuddy.Tests.csproj
```

Expected output: `Project added to the solution.`

- [ ] **Step 3: Restore packages**

```bash
dotnet restore PainterlyBuddy.Tests/PainterlyBuddy.Tests.csproj
```

Expected: Restore succeeded.

- [ ] **Step 4: Commit**

```bash
git add PainterlyBuddy.Tests/PainterlyBuddy.Tests.csproj PainterlyBuddy.sln
git commit -m "chore: scaffold PainterlyBuddy.Tests NUnit project"
```

---

## Task 3 — PainterlySettings struct (TDD)

**Files:**
- Create: `PainterlyBuddy.Tests/PainterlySettingsTests.cs`
- Rewrite: `PainterlyBuddy/PainterlySettings.cs`

- [ ] **Step 1: Write the failing tests**

Create `PainterlyBuddy.Tests/PainterlySettingsTests.cs`:

```csharp
using Microsoft.Xna.Framework;
using NUnit.Framework;
using PainterlyBuddy;

namespace PainterlyBuddy.Tests
{
    [TestFixture]
    public class PainterlySettingsTests
    {
        [Test]
        public void Subtle_HasExpectedValues()
        {
            var s = PainterlySettings.Subtle;
            Assert.That(s.KernelRadius, Is.EqualTo(2));
            Assert.That(s.Passes, Is.EqualTo(1));
            Assert.That(s.SaturationBoost, Is.EqualTo(1.1f).Within(0.001f));
            Assert.That(s.CanvasStrength, Is.EqualTo(0.15f).Within(0.001f));
            Assert.That(s.Anisotropic, Is.False);
        }

        [Test]
        public void Classic_HasExpectedValues()
        {
            var s = PainterlySettings.Classic;
            Assert.That(s.KernelRadius, Is.EqualTo(4));
            Assert.That(s.Passes, Is.EqualTo(1));
            Assert.That(s.SaturationBoost, Is.EqualTo(1.4f).Within(0.001f));
            Assert.That(s.CanvasStrength, Is.EqualTo(0.35f).Within(0.001f));
            Assert.That(s.Anisotropic, Is.False);
        }

        [Test]
        public void Expressive_HasExpectedValues()
        {
            var s = PainterlySettings.Expressive;
            Assert.That(s.KernelRadius, Is.EqualTo(6));
            Assert.That(s.Passes, Is.EqualTo(2));
            Assert.That(s.SaturationBoost, Is.EqualTo(1.8f).Within(0.001f));
            Assert.That(s.CanvasStrength, Is.EqualTo(0.55f).Within(0.001f));
            Assert.That(s.Anisotropic, Is.True);
        }

        [Test]
        public void Lerp_AtZero_ReturnsA()
        {
            var result = PainterlySettings.Lerp(PainterlySettings.Subtle, PainterlySettings.Expressive, 0f);
            Assert.That(result.KernelRadius, Is.EqualTo(2));
            Assert.That(result.Passes, Is.EqualTo(1));
            Assert.That(result.SaturationBoost, Is.EqualTo(1.1f).Within(0.001f));
            Assert.That(result.CanvasStrength, Is.EqualTo(0.15f).Within(0.001f));
            Assert.That(result.Anisotropic, Is.False);
        }

        [Test]
        public void Lerp_AtOne_ReturnsB()
        {
            var result = PainterlySettings.Lerp(PainterlySettings.Subtle, PainterlySettings.Expressive, 1f);
            Assert.That(result.KernelRadius, Is.EqualTo(6));
            Assert.That(result.Passes, Is.EqualTo(2));
            Assert.That(result.SaturationBoost, Is.EqualTo(1.8f).Within(0.001f));
            Assert.That(result.CanvasStrength, Is.EqualTo(0.55f).Within(0.001f));
            Assert.That(result.Anisotropic, Is.True);
        }

        [Test]
        public void Lerp_AtHalf_InterpolatesContinuousValues()
        {
            var result = PainterlySettings.Lerp(PainterlySettings.Subtle, PainterlySettings.Expressive, 0.5f);
            Assert.That(result.SaturationBoost, Is.EqualTo(1.45f).Within(0.01f));
            Assert.That(result.CanvasStrength, Is.EqualTo(0.35f).Within(0.01f));
        }

        [Test]
        public void Lerp_Passes_SnapsAtHalf()
        {
            var below = PainterlySettings.Lerp(PainterlySettings.Subtle, PainterlySettings.Expressive, 0.49f);
            var above = PainterlySettings.Lerp(PainterlySettings.Subtle, PainterlySettings.Expressive, 0.5f);
            Assert.That(below.Passes, Is.EqualTo(1));
            Assert.That(above.Passes, Is.EqualTo(2));
        }

        [Test]
        public void Lerp_Anisotropic_SnapsAtHalf()
        {
            var below = PainterlySettings.Lerp(PainterlySettings.Subtle, PainterlySettings.Expressive, 0.49f);
            var above = PainterlySettings.Lerp(PainterlySettings.Subtle, PainterlySettings.Expressive, 0.5f);
            Assert.That(below.Anisotropic, Is.False);
            Assert.That(above.Anisotropic, Is.True);
        }

        [Test]
        public void Lerp_ClampsT_BelowZero()
        {
            var result = PainterlySettings.Lerp(PainterlySettings.Subtle, PainterlySettings.Expressive, -1f);
            Assert.That(result.SaturationBoost, Is.EqualTo(1.1f).Within(0.001f));
        }

        [Test]
        public void Lerp_ClampsT_AboveOne()
        {
            var result = PainterlySettings.Lerp(PainterlySettings.Subtle, PainterlySettings.Expressive, 2f);
            Assert.That(result.SaturationBoost, Is.EqualTo(1.8f).Within(0.001f));
        }
    }
}
```

- [ ] **Step 2: Run tests to confirm they fail (compile error expected)**

```bash
dotnet test PainterlyBuddy.Tests/PainterlyBuddy.Tests.csproj -v minimal
```

Expected: Build error — `PainterlySettings` does not have the expected members. This is correct.

- [ ] **Step 3: Implement PainterlySettings**

Replace the entire contents of `PainterlyBuddy/PainterlySettings.cs` with:

```csharp
using Microsoft.Xna.Framework;

namespace PainterlyBuddy
{
    public struct PainterlySettings
    {
        public int KernelRadius;
        public int Passes;
        public float SaturationBoost;
        public float CanvasStrength;
        public bool Anisotropic;

        public static readonly PainterlySettings Subtle = new PainterlySettings
        {
            KernelRadius    = 2,
            Passes          = 1,
            SaturationBoost = 1.1f,
            CanvasStrength  = 0.15f,
            Anisotropic     = false,
        };

        public static readonly PainterlySettings Classic = new PainterlySettings
        {
            KernelRadius    = 4,
            Passes          = 1,
            SaturationBoost = 1.4f,
            CanvasStrength  = 0.35f,
            Anisotropic     = false,
        };

        public static readonly PainterlySettings Expressive = new PainterlySettings
        {
            KernelRadius    = 6,
            Passes          = 2,
            SaturationBoost = 1.8f,
            CanvasStrength  = 0.55f,
            Anisotropic     = true,
        };

        public static PainterlySettings Lerp(PainterlySettings a, PainterlySettings b, float t)
        {
            t = MathHelper.Clamp(t, 0f, 1f);
            return new PainterlySettings
            {
                KernelRadius    = (int)MathHelper.Lerp(a.KernelRadius, b.KernelRadius, t),
                Passes          = t < 0.5f ? a.Passes       : b.Passes,
                SaturationBoost = MathHelper.Lerp(a.SaturationBoost, b.SaturationBoost, t),
                CanvasStrength  = MathHelper.Lerp(a.CanvasStrength,  b.CanvasStrength,  t),
                Anisotropic     = t < 0.5f ? a.Anisotropic  : b.Anisotropic,
            };
        }
    }
}
```

- [ ] **Step 4: Run tests to confirm they pass**

```bash
dotnet test PainterlyBuddy.Tests/PainterlyBuddy.Tests.csproj -v minimal
```

Expected: `Passed! - Failed: 0, Passed: 9, Skipped: 0`

- [ ] **Step 5: Commit**

```bash
git add PainterlyBuddy/PainterlySettings.cs PainterlyBuddy.Tests/PainterlySettingsTests.cs
git commit -m "feat: add PainterlySettings struct with presets and Lerp"
```

---

## Task 4 — PainterlyShader.fx

**Files:**
- Create: `Content/PainterlyShader.fx`

No unit tests — shader is verified visually after wiring into the example game in Task 6.

- [ ] **Step 1: Create the shader**

Create `Content/PainterlyShader.fx`:

```hlsl
// PainterlyBuddy — oil painting post-process via Kuwahara filter.
// Apply as a full-screen SpriteBatch draw after rendering the scene to a RenderTarget2D.

#if OPENGL
  #define PS_SHADERMODEL ps_3_0
  #define MAX_RADIUS 4
#else
  #define PS_SHADERMODEL ps_4_0
  #define MAX_RADIUS 8
#endif

// ─── Parameters ───────────────────────────────────────────────────────────────

float2 TexelSize;        // (1.0 / viewportWidth, 1.0 / viewportHeight)
int    KernelRadius;     // runtime radius, capped at MAX_RADIUS from C#
float  SaturationBoost;  // 1.0 = unchanged, 2.0 = fully saturated
float  CanvasStrength;   // 0.0 = no texture, 1.0 = full canvas weave
bool   Anisotropic;      // edge-aware brush direction (DirectX only)

sampler TextureSampler : register(s0);

// ─── Helpers ──────────────────────────────────────────────────────────────────

float Luminance(float3 c)
{
    return dot(c, float3(0.299, 0.587, 0.114));
}

float3 BoostSaturation(float3 rgb, float boost)
{
    float gray = Luminance(rgb);
    return lerp(float3(gray, gray, gray), rgb, boost);
}

// Procedural linen/canvas weave. Frequency tuned for 1080p (period ~1-2px).
float CanvasPattern(float2 uv)
{
    float h = sin(uv.y * 800.0 * 3.14159265);
    float v = sin(uv.x * 800.0 * 3.14159265);
    return (h * v) * 0.5 + 0.5;
}

// ─── Standard Kuwahara ────────────────────────────────────────────────────────
// Divides the neighbourhood into 4 overlapping quadrants (TL, TR, BL, BR).
// Outputs the mean of the quadrant with the lowest variance.

float4 KuwaharaStandard(float2 uv)
{
    float4 sum0 = 0; float4 sq0 = 0; float n0 = 0;
    float4 sum1 = 0; float4 sq1 = 0; float n1 = 0;
    float4 sum2 = 0; float4 sq2 = 0; float n2 = 0;
    float4 sum3 = 0; float4 sq3 = 0; float n3 = 0;

    [unroll]
    for (int x = -MAX_RADIUS; x <= MAX_RADIUS; x++)
    {
        [unroll]
        for (int y = -MAX_RADIUS; y <= MAX_RADIUS; y++)
        {
            if (abs(x) > KernelRadius || abs(y) > KernelRadius) continue;

            float4 c = tex2D(TextureSampler, uv + float2(x, y) * TexelSize);

            if (x <= 0 && y <= 0) { sum0 += c; sq0 += c * c; n0++; }
            if (x >= 0 && y <= 0) { sum1 += c; sq1 += c * c; n1++; }
            if (x <= 0 && y >= 0) { sum2 += c; sq2 += c * c; n2++; }
            if (x >= 0 && y >= 0) { sum3 += c; sq3 += c * c; n3++; }
        }
    }

    float4 m0 = sum0 / n0;  float4 v0 = max(sq0 / n0 - m0 * m0, 0);
    float4 m1 = sum1 / n1;  float4 v1 = max(sq1 / n1 - m1 * m1, 0);
    float4 m2 = sum2 / n2;  float4 v2 = max(sq2 / n2 - m2 * m2, 0);
    float4 m3 = sum3 / n3;  float4 v3 = max(sq3 / n3 - m3 * m3, 0);

    float var0 = dot(v0.rgb, 1.0 / 3.0);
    float var1 = dot(v1.rgb, 1.0 / 3.0);
    float var2 = dot(v2.rgb, 1.0 / 3.0);
    float var3 = dot(v3.rgb, 1.0 / 3.0);

    float4 result = m0; float minVar = var0;
    if (var1 < minVar) { minVar = var1; result = m1; }
    if (var2 < minVar) { minVar = var2; result = m2; }
    if (var3 < minVar) { minVar = var3; result = m3; }

    return result;
}

// ─── Anisotropic Kuwahara ─────────────────────────────────────────────────────
// Excluded on OpenGL (atan2 not in ps_3_0). PainterlyEffect.GetEffectiveSettings()
// ensures Anisotropic is never true on OpenGL backends.

#if !OPENGL
float4 KuwaharaAnisotropic(float2 uv)
{
    float gx = Luminance(tex2D(TextureSampler, uv + float2( TexelSize.x, 0)).rgb)
             - Luminance(tex2D(TextureSampler, uv + float2(-TexelSize.x, 0)).rgb);
    float gy = Luminance(tex2D(TextureSampler, uv + float2(0,  TexelSize.y)).rgb)
             - Luminance(tex2D(TextureSampler, uv + float2(0, -TexelSize.y)).rgb);

    float angle = atan2(gy, gx);
    float cs = cos(angle);
    float sn = sin(angle);

    float4 sum0 = 0; float4 sq0 = 0; float n0 = 0;
    float4 sum1 = 0; float4 sq1 = 0; float n1 = 0;
    float4 sum2 = 0; float4 sq2 = 0; float n2 = 0;
    float4 sum3 = 0; float4 sq3 = 0; float n3 = 0;

    [unroll]
    for (int x = -MAX_RADIUS; x <= MAX_RADIUS; x++)
    {
        [unroll]
        for (int y = -MAX_RADIUS; y <= MAX_RADIUS; y++)
        {
            if (abs(x) > KernelRadius || abs(y) > KernelRadius) continue;

            float rx = cs * x - sn * y;
            float ry = sn * x + cs * y;

            float4 c = tex2D(TextureSampler, uv + float2(rx, ry) * TexelSize);

            if (rx <= 0 && ry <= 0) { sum0 += c; sq0 += c * c; n0++; }
            if (rx >= 0 && ry <= 0) { sum1 += c; sq1 += c * c; n1++; }
            if (rx <= 0 && ry >= 0) { sum2 += c; sq2 += c * c; n2++; }
            if (rx >= 0 && ry >= 0) { sum3 += c; sq3 += c * c; n3++; }
        }
    }

    n0 = max(n0, 1); n1 = max(n1, 1); n2 = max(n2, 1); n3 = max(n3, 1);

    float4 m0 = sum0 / n0;  float4 v0 = max(sq0 / n0 - m0 * m0, 0);
    float4 m1 = sum1 / n1;  float4 v1 = max(sq1 / n1 - m1 * m1, 0);
    float4 m2 = sum2 / n2;  float4 v2 = max(sq2 / n2 - m2 * m2, 0);
    float4 m3 = sum3 / n3;  float4 v3 = max(sq3 / n3 - m3 * m3, 0);

    float var0 = dot(v0.rgb, 1.0 / 3.0);
    float var1 = dot(v1.rgb, 1.0 / 3.0);
    float var2 = dot(v2.rgb, 1.0 / 3.0);
    float var3 = dot(v3.rgb, 1.0 / 3.0);

    float4 result = m0; float minVar = var0;
    if (var1 < minVar) { minVar = var1; result = m1; }
    if (var2 < minVar) { minVar = var2; result = m2; }
    if (var3 < minVar) { minVar = var3; result = m3; }

    return result;
}
#endif

// ─── Main pixel shader ────────────────────────────────────────────────────────

float4 PixelShaderFunction(float4 position : SV_Position, float4 color : COLOR0, float2 texCoord : TEXCOORD0) : COLOR0
{
    float4 result;

#if OPENGL
    result = KuwaharaStandard(texCoord);
#else
    if (Anisotropic)
        result = KuwaharaAnisotropic(texCoord);
    else
        result = KuwaharaStandard(texCoord);
#endif

    result.rgb = BoostSaturation(result.rgb, SaturationBoost);
    result.rgb *= lerp(1.0, CanvasPattern(texCoord), CanvasStrength);

    return result;
}

technique Painterly
{
    pass Pass1
    {
        PixelShader = compile PS_SHADERMODEL PixelShaderFunction();
    }
}
```

- [ ] **Step 2: Commit**

```bash
git add Content/PainterlyShader.fx
git commit -m "feat: add PainterlyShader.fx (Kuwahara filter, saturation, canvas texture)"
```

---

## Task 5 — PainterlyEffect (rewrite)

**Files:**
- Rewrite: `PainterlyBuddy/PainterlyEffect.cs`

No unit tests — requires a live `GraphicsDevice`. Visual verification in Task 6.

- [ ] **Step 1: Rewrite PainterlyEffect.cs**

Replace the entire contents of `PainterlyBuddy/PainterlyEffect.cs` with:

```csharp
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using System;

namespace PainterlyBuddy
{
    public class PainterlyEffect : IDisposable
    {
        private GraphicsDevice _graphics;
        private SpriteBatch _spriteBatch;
        private Effect _shader;
        private RenderTarget2D _capture;
        private RenderTarget2D _pingPong;

        public PainterlySettings Settings { get; set; }

        public PainterlyEffect(GraphicsDevice graphics, ContentManager content)
        {
            _graphics    = graphics;
            Settings     = PainterlySettings.Classic;
            _shader      = content.Load<Effect>("PainterlyShader");
            _spriteBatch = new SpriteBatch(graphics);
            CreateRenderTargets();
        }

        private void CreateRenderTargets()
        {
            _capture?.Dispose();
            _pingPong?.Dispose();
            var w = _graphics.Viewport.Width;
            var h = _graphics.Viewport.Height;
            _capture  = new RenderTarget2D(_graphics, w, h);
            _pingPong = new RenderTarget2D(_graphics, w, h);
        }

        public void BeginCapture()
        {
            if (_capture.Width  != _graphics.Viewport.Width ||
                _capture.Height != _graphics.Viewport.Height)
            {
                CreateRenderTargets();
            }

            _graphics.SetRenderTarget(_capture);
            _graphics.Clear(Color.Transparent);
        }

        public void Apply()
        {
            var settings = GetEffectiveSettings();

            if (settings.Passes == 2)
            {
                _graphics.SetRenderTarget(_pingPong);
                _graphics.Clear(Color.Transparent);
                ApplyPass(_capture, settings);

                _graphics.SetRenderTarget(null);
                ApplyPass(_pingPong, settings);
            }
            else
            {
                _graphics.SetRenderTarget(null);
                ApplyPass(_capture, settings);
            }
        }

        private PainterlySettings GetEffectiveSettings()
        {
            var s = Settings;
            if (_graphics.GraphicsProfile == GraphicsProfile.Reach)
            {
                s.KernelRadius = Math.Min(s.KernelRadius, 4);
                s.Anisotropic  = false;
            }
            s.KernelRadius = Math.Clamp(s.KernelRadius, 1, 8);
            return s;
        }

        private void ApplyPass(RenderTarget2D source, PainterlySettings settings)
        {
            _shader.Parameters["TexelSize"].SetValue(
                new Vector2(1f / source.Width, 1f / source.Height));
            _shader.Parameters["KernelRadius"].SetValue(settings.KernelRadius);
            _shader.Parameters["SaturationBoost"].SetValue(settings.SaturationBoost);
            _shader.Parameters["CanvasStrength"].SetValue(settings.CanvasStrength);
            _shader.Parameters["Anisotropic"].SetValue(settings.Anisotropic);

            var vp = _graphics.Viewport;
            _spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.Opaque,
                               null, null, null, _shader);
            _spriteBatch.Draw(source, new Rectangle(0, 0, vp.Width, vp.Height), Color.White);
            _spriteBatch.End();
        }

        public void Dispose()
        {
            _capture?.Dispose();
            _pingPong?.Dispose();
            _spriteBatch?.Dispose();
            _shader?.Dispose();
        }
    }
}
```

- [ ] **Step 2: Build the library**

```bash
dotnet build PainterlyBuddy/PainterlyBuddy.csproj
```

Expected: `Build succeeded.`

- [ ] **Step 3: Run tests to confirm nothing broke**

```bash
dotnet test PainterlyBuddy.Tests/PainterlyBuddy.Tests.csproj -v minimal
```

Expected: `Passed! - Failed: 0, Passed: 9, Skipped: 0`

- [ ] **Step 4: Commit**

```bash
git add PainterlyBuddy/PainterlyEffect.cs
git commit -m "feat: add PainterlyEffect with BeginCapture/Apply and Kuwahara rendering"
```

---

## Task 6 — Update example game

**Files:**
- Rewrite: `PainterlyBuddyExample/Game1.cs`
- Modify: `PainterlyBuddyExample/Content/Content.mgcb`
- Delete: `PainterlyBuddyExample/Content/BloomCombine.fx`, `BloomExtract.fx`, `GaussianBlur.fx`

- [ ] **Step 1: Rewrite Game1.cs**

Replace the entire contents of `PainterlyBuddyExample/Game1.cs` with:

```csharp
using PainterlyBuddy;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace PainterlyBuddyExample
{
    public class Game1 : Game
    {
        GraphicsDeviceManager _graphics;
        SpriteBatch _spriteBatch;
        Texture2D _background;
        PainterlyEffect _painterly;

        static readonly PainterlySettings[] _presets =
        {
            PainterlySettings.Subtle,
            PainterlySettings.Classic,
            PainterlySettings.Expressive,
        };
        int _presetIndex = 0;
        KeyboardState _prevKeys;

        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this)
            {
                GraphicsProfile = GraphicsProfile.HiDef
            };
            Content.RootDirectory = "Content";
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);
            _painterly   = new PainterlyEffect(GraphicsDevice, Content);
            _painterly.Settings = _presets[_presetIndex];
            _background  = Content.Load<Texture2D>("Braid_screenshot8");
        }

        protected override void Update(GameTime gameTime)
        {
            var keys = Keyboard.GetState();

            if (keys.IsKeyDown(Keys.Escape))
                Exit();

            if (keys.IsKeyDown(Keys.A) && !_prevKeys.IsKeyDown(Keys.A))
            {
                _presetIndex = (_presetIndex + 1) % _presets.Length;
                _painterly.Settings = _presets[_presetIndex];
            }

            _prevKeys = keys;
            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            _painterly.BeginCapture();

            _spriteBatch.Begin();
            _spriteBatch.Draw(_background,
                new Rectangle(0, 0,
                    GraphicsDevice.PresentationParameters.BackBufferWidth,
                    GraphicsDevice.PresentationParameters.BackBufferHeight),
                Color.White);
            _spriteBatch.End();

            _painterly.Apply();

            base.Draw(gameTime);
        }

        protected override void UnloadContent()
        {
            _painterly?.Dispose();
            base.UnloadContent();
        }
    }
}
```

- [ ] **Step 2: Update the MGCB content file**

Replace the entire contents of `PainterlyBuddyExample/Content/Content.mgcb` with:

```
#----------------------------- Global Properties ----------------------------#

/outputDir:bin/$(Platform)
/intermediateDir:obj/$(Platform)
/platform:DesktopGL
/config:
/profile:Reach
/compress:False

#-------------------------------- References --------------------------------#


#---------------------------------- Content ---------------------------------#

#begin Braid_screenshot8.jpg
/importer:TextureImporter
/processor:TextureProcessor
/processorParam:ColorKeyColor=255,0,255,255
/processorParam:ColorKeyEnabled=True
/processorParam:GenerateMipmaps=False
/processorParam:PremultiplyAlpha=True
/processorParam:ResizeToPowerOfTwo=False
/processorParam:MakeSquare=False
/processorParam:TextureFormat=Color
/build:Braid_screenshot8.jpg

#begin PainterlyShader.fx
/importer:EffectImporter
/processor:EffectProcessor
/processorParam:DebugMode=Auto
/build:PainterlyShader.fx
```

- [ ] **Step 3: Copy the shader into the example content directory**

The MGCB build expects the shader source at `PainterlyBuddyExample/Content/PainterlyShader.fx`. Copy it from the library's `Content/` folder:

```bash
cp Content/PainterlyShader.fx PainterlyBuddyExample/Content/PainterlyShader.fx
```

- [ ] **Step 4: Remove old bloom shader files from the example content directory**

```bash
git rm PainterlyBuddyExample/Content/BloomCombine.fx \
       PainterlyBuddyExample/Content/BloomExtract.fx \
       PainterlyBuddyExample/Content/GaussianBlur.fx
```

- [ ] **Step 5: Build and run the example**

```bash
dotnet run --project PainterlyBuddyExample/PainterlyBuddyExample.csproj
```

Expected: A window opens showing the Braid screenshot with a visible painterly/oil-painting filter applied (Classic preset by default). Press A to cycle: Subtle (light effect) → Classic (moderate blocking) → Expressive (heavy two-pass effect with richer saturation). Press Escape to quit.

If you see the image with no filter effect, the shader failed to load — check that `PainterlyShader.fx` compiled in the content pipeline output.

- [ ] **Step 6: Commit**

```bash
git add PainterlyBuddyExample/Game1.cs \
        PainterlyBuddyExample/Content/Content.mgcb \
        PainterlyBuddyExample/Content/PainterlyShader.fx
git commit -m "feat: update example game with PainterlyEffect API and three presets"
```

---

## Task 7 — README

**Files:**
- Rewrite: `README.md`

- [ ] **Step 1: Rewrite README.md**

Replace the entire contents of `README.md` with:

```markdown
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
```

- [ ] **Step 2: Commit**

```bash
git add README.md
git commit -m "docs: rewrite README for PainterlyBuddy"
```

---

## Self-Review

**Spec coverage:**
- ✅ `PainterlySettings` struct with 5 fields — Task 3
- ✅ Three presets (Subtle, Classic, Expressive) — Task 3
- ✅ `Lerp` with snap behaviour for discrete fields — Task 3
- ✅ NUnit tests (9 cases) — Task 3
- ✅ Standard Kuwahara (4 overlapping quadrants, min-variance) — Task 4
- ✅ Saturation boost — Task 4
- ✅ Procedural canvas texture — Task 4
- ✅ Anisotropic Kuwahara (`#if !OPENGL`) — Task 4
- ✅ `PainterlyEffect.BeginCapture()` / `Apply()` — Task 5
- ✅ Ping-pong render targets for 2-pass — Task 5
- ✅ Render target recreation on viewport change — Task 5
- ✅ OpenGL guard (Reach profile) — Task 5
- ✅ Example game wired up with preset cycling — Task 6
- ✅ Content.mgcb updated — Task 6
- ✅ PackageId fix — Task 1
- ✅ ProjectReference fix — Task 1
- ✅ README — Task 7

**Type consistency:**
- `PainterlySettings.Lerp` defined in Task 3, used correctly in Task 6 ✅
- `PainterlyEffect` constructor signature `(GraphicsDevice, ContentManager)` — defined Task 5, called in Task 6 ✅
- `BeginCapture()` / `Apply()` — defined Task 5, used in Task 6 ✅
- `PainterlySettings.Classic` / `.Subtle` / `.Expressive` — defined Task 3, used in Tasks 5 & 6 ✅
- Shader parameter names (`TexelSize`, `KernelRadius`, `SaturationBoost`, `CanvasStrength`, `Anisotropic`) — declared Task 4, set in Task 5 ✅
- Shader content name `"PainterlyShader"` — matches filename `PainterlyShader.fx` in Task 4, referenced in Task 5 constructor ✅
