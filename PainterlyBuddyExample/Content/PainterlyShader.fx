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

float2 TexelSize;          // (1.0 / viewportWidth, 1.0 / viewportHeight)
int    KernelRadius;       // runtime radius, capped at MAX_RADIUS from C#
float  SaturationBoost;    // 1.0 = unchanged, 2.0 = fully saturated
float  CanvasStrength;     // 0.0 = no texture, 1.0 = full canvas weave
float2 CanvasFrequency;    // per-axis frequency computed from CanvasPixelPeriod in C#
bool   FinalPass;          // true only on the last pass — gates saturation and canvas
bool   Anisotropic;        // edge-aware brush direction (DirectX only)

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

// Procedural linen/canvas weave. CanvasFrequency.xy are per-axis so threads are square in pixels.
// Amplitude 0.15 keeps floor at 0.7 — never goes black at any CanvasStrength.
float CanvasPattern(float2 uv)
{
    float h = sin(uv.y * CanvasFrequency.y * 3.14159265);
    float v = sin(uv.x * CanvasFrequency.x * 3.14159265);
    return (h * v) * 0.15 + 0.85;
}

// ─── Standard Kuwahara ────────────────────────────────────────────────────────
// Divides the neighbourhood into 4 overlapping quadrants (TL, TR, BL, BR).
// Outputs the mean of the quadrant with the lowest variance.
// Note: [unroll] is omitted on OpenGL (ps_3_0 has only 32 temp registers;
// unrolling a 9×9 loop overflows them). Dynamic loops are fine on ps_3_0.

float4 KuwaharaStandard(float2 uv)
{
    float4 sum0 = 0; float4 sq0 = 0; float n0 = 0;
    float4 sum1 = 0; float4 sq1 = 0; float n1 = 0;
    float4 sum2 = 0; float4 sq2 = 0; float n2 = 0;
    float4 sum3 = 0; float4 sq3 = 0; float n3 = 0;

#if !OPENGL
    [unroll]
#endif
    for (int x = -MAX_RADIUS; x <= MAX_RADIUS; x++)
    {
#if !OPENGL
        [unroll]
#endif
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

    n0 = max(n0, 1); n1 = max(n1, 1); n2 = max(n2, 1); n3 = max(n3, 1);

    float4 m0 = sum0 / n0;  float4 v0 = max(sq0 / n0 - m0 * m0, 0);
    float4 m1 = sum1 / n1;  float4 v1 = max(sq1 / n1 - m1 * m1, 0);
    float4 m2 = sum2 / n2;  float4 v2 = max(sq2 / n2 - m2 * m2, 0);
    float4 m3 = sum3 / n3;  float4 v3 = max(sq3 / n3 - m3 * m3, 0);

    float var0 = dot(v0.rgb, float3(1.0/3.0, 1.0/3.0, 1.0/3.0));
    float var1 = dot(v1.rgb, float3(1.0/3.0, 1.0/3.0, 1.0/3.0));
    float var2 = dot(v2.rgb, float3(1.0/3.0, 1.0/3.0, 1.0/3.0));
    float var3 = dot(v3.rgb, float3(1.0/3.0, 1.0/3.0, 1.0/3.0));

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

    float var0 = dot(v0.rgb, float3(1.0/3.0, 1.0/3.0, 1.0/3.0));
    float var1 = dot(v1.rgb, float3(1.0/3.0, 1.0/3.0, 1.0/3.0));
    float var2 = dot(v2.rgb, float3(1.0/3.0, 1.0/3.0, 1.0/3.0));
    float var3 = dot(v3.rgb, float3(1.0/3.0, 1.0/3.0, 1.0/3.0));

    float4 result = m0; float minVar = var0;
    if (var1 < minVar) { minVar = var1; result = m1; }
    if (var2 < minVar) { minVar = var2; result = m2; }
    if (var3 < minVar) { minVar = var3; result = m3; }

    return result;
}
#endif

// ─── Main pixel shader ────────────────────────────────────────────────────────

float4 PixelShaderFunction(float4 color : COLOR0, float2 texCoord : TEXCOORD0) : COLOR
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

    if (FinalPass)
    {
        result.rgb = BoostSaturation(result.rgb, SaturationBoost);
        result.rgb *= lerp(1.0, CanvasPattern(texCoord), CanvasStrength);
    }

    return result;
}

technique Painterly
{
    pass Pass1
    {
        PixelShader = compile PS_SHADERMODEL PixelShaderFunction();
    }
}
