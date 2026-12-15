// Custom/SimpleTerrain (compact). Tilemap in one quad; red channel = tile id: 0 Water, 1 Metal, 2 Dirt, 3 Grass.
// Pipeline: snap to pixel grid -> bilinear tile blend + noise wobble -> land/water -> grass overlay.
// Dirt has its own texture: light/dark patches, single-pixel specks and small pebbles.
// Metal is a plated floor: seams, bevel lines, rivets, brushed streaks and grime.
Shader "Custom/SimpleTerrain"
{
    Properties
    {
        [HideInInspector] _MapTex ("Map", 2D) = "black" {}
        [HideInInspector] _MapSize ("Map Size", Vector) = (32,32,0,0)
        [HideInInspector] _PPU ("Pixels per tile", Float) = 32
        [HideInInspector] _C0 ("Water base (not used)", Color) = (0.06, 0.49, 0.67, 1)
        [Header(Borders)] _Wobble ("Border wobble", Float) = -0.05
        [Space][Header(Grass edges)] _BottomWobble ("Grass bottom wobble (0 = flat)", Range(0,1)) = 0.38
        _ShadowSize ("Grass shadow base height (pixels)", Range(0,4)) = 1.23
        _ShadowSpike ("Grass shadow spike height (pixels)", Range(0,6)) = 1.84
        _BladeLength ("Grass blade length (pixels)", Range(0,6)) = 1.17
        _TipChance ("Grass tips on top", Range(0,1)) = 0.56
        [Space][Header(Grass patches and tufts)] _PatchScale ("Patch scale (higher = smaller patches)", Range(0.1, 3)) = 1.1
        _PatchStretch ("Patch stretch sideways", Range(1, 5)) = 1.76
        _PatchDarkCut ("Dark patch amount", Range(0, 1)) = 0.19
        _PatchLightCut ("Light patch amount", Range(0, 1)) = 0.59
        _PatchRagged ("Patch edge raggedness", Range(0, 0.5)) = 0.13
        _PatchDrift ("Patch drift speed (0 = still)", Float) = 0
        _TuftDensity ("Tuft density (0 = none)", Range(0, 0.4)) = 0.25
        _PatchTips ("Patch leaf tips on top (0 = off)", Range(0, 1)) = 0.5
        _PatchNibs ("Patch leaf nibs on sides (0 = off)", Range(0, 1)) = 0.6
        [Space][Header(Dirt texture)] _DirtPatchScale ("Dirt patch scale (higher = smaller patches)", Range(0.1, 3)) = 1.3
        _DirtPatchStretch ("Dirt patch stretch sideways", Range(1, 5)) = 1.5
        _DirtDarkCut ("Dirt dark patch amount", Range(0, 1)) = 0.3
        _DirtLightCut ("Dirt light patch amount", Range(0, 1)) = 0.68
        _DirtRagged ("Dirt patch edge raggedness", Range(0, 0.5)) = 0.15
        _DirtSpeck ("Dirt speck density (0 = none)", Range(0, 0.2)) = 0.06
        _PebbleDensity ("Pebble density (0 = none)", Range(0, 0.5)) = 0.18
        [Space][Header(Metal floor)] _MetalPanel ("Metal panel size (pixels)", Range(8, 64)) = 32
        _MetalGrime ("Metal grime amount", Range(0, 0.6)) = 0.25
        [Toggle] _MetalRivets ("Metal rivets", Float) = 1
        [Space][Header(Water depth)] _DepthTop ("Water depth, top shore (tiles, 0 = off)", Range(0, 2)) = 0.5
        _DepthSide ("Water depth, sides (tiles, 0 = off)", Range(0, 2)) = 0
        _BankShadowSize ("Bank shadow under top shore (pixels, 0 = off)", Range(0, 8)) = 5
        _SideShadowSize ("Bank shadow left of land on side shores (pixels, 0 = off)", Range(0, 8)) = 2
        _ShadowWobble ("Shadow wobble (pixels, animated)", Range(0, 3)) = 1.5
        [Space][Header(Water shore line)] _EdgeLine ("Edge line strength (sides)", Range(0,1)) = 0.389
        _TopEdgeLine ("Edge line strength (top shore)", Range(0,1)) = 0.85
        _EdgeLap ("Waterline rise and fall (pixels)", Range(0,4)) = 2
        _EdgeLapSpeed ("Waterline rise and fall speed", Float) = 0.6
        [Space][Header(Water motion)] _WaveSpeed ("Bank shadow wobble speed", Float) = 0.5
        [Space][Header(Water ripples)] _RippleSpread ("Ripple spread (pixels each side)", Range(2,16)) = 3.34
        _RippleTrail ("Ripple trail length (pixels)", Range(0,6)) = 2.42
        _RippleSpeed ("Ripple speed", Float) = 1
        _RippleOpen ("Ripple chance, open water", Range(0,1)) = 0.29
        _RippleShore ("Ripple chance, near shore", Range(0,1)) = 0.525
        [Space][Header(Water colors)] _W0 ("Water 1 (shore)", Color) = (0.15, 0.42, 0.47, 1)
        _W1 ("Water 2", Color) = (0.25, 0.50, 0.56, 1)
        _W2 ("Water 3 (deep)", Color) = (0.17, 0.52, 0.58, 1)
        _BankShadow ("Bank shadow on water", Color) = (0.09, 0.30, 0.36, 1)
        _EdgeColor ("Edge line", Color) = (0.69, 0.85, 0.89, 1)
        _RippleColor ("Ripple", Color) = (1, 1, 1, 1)
        [Space][Header(Land colors)] _C1 ("Metal (main tone)", Color) = (0.74, 0.75, 0.65, 1)
        _MetalDark ("Metal dark plate", Color) = (0.66, 0.67, 0.58, 1)
        _MetalLight ("Metal light plate", Color) = (0.80, 0.81, 0.71, 1)
        _MetalSeam ("Metal seam", Color) = (0.38, 0.40, 0.34, 1)
        _MetalHighlight ("Metal bevel highlight", Color) = (0.88, 0.89, 0.80, 1)
        _RivetColor ("Rivet", Color) = (0.94, 0.94, 0.89, 1)
        _C2 ("Dirt (main tone)", Color) = (0.45, 0.30, 0.18, 1)
        _DirtPatchDark ("Dirt patch dark", Color) = (0.40, 0.26, 0.15, 1)
        _DirtPatchLight ("Dirt patch light", Color) = (0.51, 0.35, 0.22, 1)
        _DirtSpeckDark ("Dirt speck dark", Color) = (0.32, 0.20, 0.11, 1)
        _DirtSpeckLight ("Dirt speck light", Color) = (0.58, 0.42, 0.28, 1)
        _PebbleLight ("Pebble light", Color) = (0.62, 0.55, 0.47, 1)
        _PebbleDark ("Pebble dark", Color) = (0.30, 0.24, 0.20, 1)
        _C3 ("Grass (main tone)", Color) = (0.45, 0.58, 0.27, 1)
        _GrassPatchDark ("Grass patch dark", Color) = (0.43, 0.56, 0.25, 1)
        _GrassPatchLight ("Grass patch light", Color) = (0.49, 0.65, 0.34, 1)
        _TuftDark ("Tuft dark", Color) = (0.44, 0.60, 0.19, 1)
        _TuftLight ("Tuft light", Color) = (0.58, 0.65, 0.37, 1)
        _GrassLight ("Grass light (top rim, tips)", Color) = (0.50, 0.67, 0.29, 1)
        _GrassDark ("Grass dark (bottom shadow, blades)", Color) = (0.12, 0.34, 0.16, 1)
    }

    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Geometry" "RenderType"="Opaque" }
        Pass
        {
            Tags { "LightMode"="Universal2D" }
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/Shaders/2D/Include/Core2D.hlsl"
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/Shaders/2D/Include/ShapeLightShared.hlsl"

            TEXTURE2D(_MapTex);
            SAMPLER(sampler_MapTex);

            CBUFFER_START(UnityPerMaterial)
                float4 _MapTex_ST, _MapSize;
                float _PPU, _Wobble, _BottomWobble, _ShadowSize, _ShadowSpike, _BladeLength, _TipChance;
                float _PatchScale, _PatchStretch, _PatchDarkCut, _PatchLightCut, _PatchRagged, _PatchDrift, _TuftDensity, _PatchTips, _PatchNibs;
                float _DirtPatchScale, _DirtPatchStretch, _DirtDarkCut, _DirtLightCut, _DirtRagged, _DirtSpeck, _PebbleDensity;
                float _MetalPanel, _MetalGrime, _MetalRivets;
                float _DepthTop, _DepthSide, _BankShadowSize, _EdgeLine, _TopEdgeLine, _EdgeLap, _EdgeLapSpeed;
                float _RippleSpread, _RippleTrail, _RippleSpeed, _RippleOpen, _RippleShore;
                float _WaveSpeed;
                float _SideShadowSize, _ShadowWobble;
                float4 _W0, _W1, _W2, _BankShadow, _EdgeColor, _RippleColor, _C0, _C1, _C2, _C3, _GrassLight, _GrassDark;
                float4 _GrassPatchDark, _GrassPatchLight, _TuftDark, _TuftLight;
                float4 _DirtPatchDark, _DirtPatchLight, _DirtSpeckDark, _DirtSpeckLight, _PebbleLight, _PebbleDark;
                float4 _MetalDark, _MetalLight, _MetalSeam, _MetalHighlight, _RivetColor;
            CBUFFER_END

            struct Attributes { float4 pos : POSITION; float2 uv : TEXCOORD0; };
            struct Varyings   { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; half2 lightingUV : TEXCOORD1; };

            // (The 2D light textures are declared by CombinedShapeLightShared.hlsl, included below.)

            Varyings vert(Attributes v)
            {
                Varyings o = (Varyings)0;
                o.pos = TransformObjectToHClip(v.pos.xyz);
                o.uv = v.uv;
                o.lightingUV = half2(ComputeScreenPos(o.pos / o.pos.w).xy);
                return o;
            }

            #include "Packages/com.unity.render-pipelines.universal/Shaders/2D/Include/CombinedShapeLightShared.hlsl"

            // ---------- Utilities ----------
            float hash21(float2 p) { p = frac(p * float2(123.34, 456.21)); p += dot(p, p + 45.32); return frac(p.x * p.y); }

            float vnoise(float2 p)
            {
                float2 i = floor(p), f = frac(p);
                f = f * f * (3 - 2 * f);
                return lerp(lerp(hash21(i), hash21(i + float2(1,0)), f.x), lerp(hash21(i + float2(0,1)), hash21(i + float2(1,1)), f.x), f.y);
            }

            // Tile id at integer tile coordinate c.
            float tileId(float2 c)
            {
                c = clamp(c, 0, _MapSize.xy - 1);
                return round(SAMPLE_TEXTURE2D_LOD(_MapTex, sampler_MapTex, (c + 0.5) / _MapSize.xy, 0).r * 255.0);
            }

            // The 4 tiles around c: (x,y)=(c, c+1x), (z,w)=(c+1y, c+1x+1y)
            float4 tiles(float2 c) { return float4(tileId(c), tileId(c + float2(1,0)), tileId(c + float2(0,1)), tileId(c + float2(1,1))); }

            float bilin(float4 v, float2 f) { return lerp(lerp(v.x, v.y, f.x), lerp(v.z, v.w, f.x), f.y); }

            // True if p (tile units) is land. Same rule as the land/water test in frag().
            bool landAt(float2 p)
            {
                float2 g = p - 0.5;
                return bilin((float4)(tiles(floor(g)) >= 1.0), frac(g)) + (vnoise(p * 2.5) - 0.5) * _Wobble > 0.5;
            }

            // Distance in PIXELS from tp to nearest land walking along dir (0 if none within maxK).
            // Steps of 4 pixels, then refines the last step pixel by pixel.
            float marchHit(float2 tp, float2 dir, int maxK)
            {
                float pxi = 1.0 / _PPU;
                [loop]
                for (int kk = 4; kk <= maxK; kk += 4)
                {
                    if (landAt(tp + dir * (kk * pxi)))
                    {
                        float hit = kk;
                        for (int r = 1; r <= 3; r++) if (landAt(tp + dir * ((kk - r) * pxi))) hit = kk - r;
                        return hit;
                    }
                }
                return 0.0;
            }

            // ---------- Grass shape ----------
            // Above 0.5 = grass. The BOTTOM edge is wobbled less so it stays flat-ish.
            float grassScore(float2 p)
            {
                float2 g = p - 0.5;
                float4 t = (float4)(tiles(floor(g)) == 3.0);
                float gy = (t.z + t.w - t.x - t.y) * 0.5, gx = abs((t.y + t.w - t.x - t.z) * 0.5);
                bool bottomEdge = (gy > 0.0) && (gy > gx);
                return bilin(t, frac(g)) + (vnoise(p * 2.5) - 0.5) * (bottomEdge ? _Wobble * _BottomWobble : _Wobble);
            }
            bool grassAt(float2 p) { return grassScore(p) > 0.5; }

            // ---------- Grass patches and tufts ----------
            // Which patch is at tp? 0 = main tone, 1 = dark patch, 2 = light patch.
            int patchClass(float2 tp)
            {
                float2 q = tp * _PatchScale;
                q.x = q.x / _PatchStretch + _Time.y * _PatchDrift * 0.05;
                float n = vnoise(q) * 0.65 + vnoise(q * 2.3 + 7.7) * 0.35;
                n += (vnoise(float2(tp.x * 6.0, tp.y * 14.0) + 3.1) - 0.5) * _PatchRagged;
                return n > _PatchLightCut ? 2 : (n < _PatchDarkCut ? 1 : 0);
            }

            float4 patchCol(int c) { return c == 1 ? _GrassPatchDark : (c == 2 ? _GrassPatchLight : _C3); }

            // Grass color at tp, including little leaves of dark/light patches poking out
            // of the patch shape: upward from the top edge, and sideways from left/right edges.
            float4 grassPatch(float2 tp, float2 px)
            {
                float pxi = 1.0 / _PPU;
                int c = patchClass(tp);

                // (1) leaf tips poking UP out of a patch (grass of that patch lies 1-2 pixels below)
                if (_PatchTips > 0.0 && hash21(float2(px.x, 61.7)) > 1.0 - _PatchTips)
                {
                    float tl = hash21(float2(px.x, 67.1)) > 0.6 ? 2.0 : 1.0;
                    int u = patchClass(tp - float2(0, tl * pxi));
                    if (u != 0 && u != c) c = u;
                }

                // (2) leaf nibs poking SIDEWAYS out of a patch (left and right)
                if (_PatchNibs > 0.0)
                {
                    float hr1 = hash21(float2(px.y, 81.3)), hr2 = hash21(float2(px.y, 83.9));
                    float sxR = floor(hr1 * hr1 * _PatchNibs * 2.99), sxL = floor(hr2 * hr2 * _PatchNibs * 2.99);
                    if (sxR >= 1.0) { int u = patchClass(tp + float2(sxR * pxi, 0)); if (u != 0 && u != c) c = u; }
                    if (sxL >= 1.0) { int u = patchClass(tp - float2(sxL * pxi, 0)); if (u != 0 && u != c) c = u; }
                }
                return patchCol(c);
            }

            // type 1 = dark three-blade tuft (5x4), type 2 = light leaf pair (5x3)
            bool tuftPixel(int type, int rx, int ry)
            {
                if (type == 1)
                {
                    if (ry == 3) return rx == 0 || rx == 2 || rx == 4;
                    if (ry == 2) return rx >= 1 && rx <= 3;
                    return ry < 2 && rx == 2;
                }
                if (ry == 2) return rx != 2;
                if (ry == 1) return rx >= 1 && rx <= 3;
                return ry == 0 && rx == 2;
            }

            // 0 = no tuft, 1 = dark tuft pixel, 2 = light tuft pixel.
            float tuft(float2 px)
            {
                float cellSize = 14.0;
                float2 cellId = floor(px / cellSize);
                if (hash21(cellId + 71.3) > _TuftDensity) return 0.0;
                float2 o = cellId * cellSize + float2(floor(hash21(cellId + 13.7) * (cellSize - 5.0)), floor(hash21(cellId + 29.3) * (cellSize - 4.0)));
                float2 rel = px - o;
                if (rel.x < 0.0 || rel.x > 4.0 || rel.y < 0.0 || rel.y > 3.0) return 0.0;
                int type = (hash21(cellId + 3.3) > 0.5) ? 1 : 2;
                if (!tuftPixel(type, (int)rel.x, (int)rel.y)) return 0.0;
                // Keep the tuft only if it sits well inside the grass (not near edges).
                if (!(grassAt((o + float2(0.5, 0.5)) / _PPU) && grassAt((o + float2(4.5, 0.5)) / _PPU) && grassAt((o + float2(0.5, 3.5)) / _PPU)
                   && grassAt((o + float2(4.5, 3.5)) / _PPU) && grassAt((o + float2(2.5, 7.5)) / _PPU) && grassAt((o + float2(2.5, -3.5)) / _PPU))) return 0.0;
                return (float)type;
            }

            // ---------- Dirt texture ----------
            // 3x2 pebble: light highlight on the top-left, dark row underneath.
            // 0 = no pebble, 1 = light pixel, 2 = dark pixel.
            float pebble(float2 px)
            {
                float cellSize = 12.0;
                float2 cellId = floor(px / cellSize);
                if (hash21(cellId + 91.7) > _PebbleDensity) return 0.0;
                float2 o = cellId * cellSize + float2(floor(hash21(cellId + 17.1) * (cellSize - 3.0)), floor(hash21(cellId + 33.9) * (cellSize - 2.0)));
                float2 rel = px - o;
                if (rel.x < 0.0 || rel.x > 2.0 || rel.y < 0.0 || rel.y > 1.0) return 0.0;

                // Only on solid dirt tiles, so pebbles don't hang over borders with other terrain.
                float2 a = floor(o / _PPU), b = floor((o + float2(2.5, 1.5)) / _PPU);
                if (tileId(a) != 2.0 || tileId(b) != 2.0) return 0.0;

                int rx = (int)rel.x, ry = (int)rel.y;
                if (ry == 1) return rx <= 1 ? 1.0 : 0.0;   // highlight (top-left)
                return 2.0;                                  // shadow row
            }

            // Dirt color at tp: main tone + light/dark patches + single-pixel specks + pebbles.
            float4 dirtColor(float2 tp, float2 px)
            {
                float2 q = tp * _DirtPatchScale;
                q.x = q.x / _DirtPatchStretch;
                float n = vnoise(q + 40.0) * 0.65 + vnoise(q * 2.3 + 57.7) * 0.35;
                n += (vnoise(float2(tp.x * 6.0, tp.y * 14.0) + 9.1) - 0.5) * _DirtRagged;
                float4 col = n > _DirtLightCut ? _DirtPatchLight : (n < _DirtDarkCut ? _DirtPatchDark : _C2);

                // Single-pixel specks
                float h = hash21(px + 5.3);
                if (h < _DirtSpeck * 0.6) col = _DirtSpeckDark;
                else if (h > 1.0 - _DirtSpeck * 0.4) col = _DirtSpeckLight;

                // Pebbles on top
                if (_PebbleDensity > 0.0)
                {
                    float p = pebble(px);
                    if (p > 0.5) col = (p < 1.5) ? _PebbleLight : _PebbleDark;
                }
                return col;
            }

            // ---------- Metal floor ----------
            // Square plates: dark seam on the left/bottom, light bevel inside it, rivets near the corners,
            // plus brushed streaks, dithered grime and single-pixel specks.
            float4 metalColor(float2 px)
            {
                float P = max(_MetalPanel, 8.0);
                float2 id = floor(px / P);
                float2 l = px - id * P;                       // pixel position inside the plate

                // Per-plate tone (3 steps)
                float tone = hash21(id + 5.7);
                float4 col = tone < 0.25 ? _MetalDark : (tone > 0.75 ? _MetalLight : _C1);

                // Brushed horizontal streaks
                float streak = hash21(float2(floor(px.x / 5.0), px.y) + 19.3);
                if (streak > 0.93) col = lerp(col, _MetalLight, 0.6);
                else if (streak < 0.03) col = lerp(col, _MetalDark, 0.6);

                // Grime: dithered dark stains following low-frequency noise
                float grime = vnoise(px / P * 1.5 + 23.0);
                if (grime < _MetalGrime && hash21(px + 2.1) > 0.5) col = _MetalDark;

                // Single-pixel specks
                float h = hash21(px + 8.8);
                if (h < 0.015) col = _MetalDark;
                else if (h > 0.99) col = _MetalLight;

                // Seam + bevel
                if (l.x < 1.0 || l.y < 1.0) col = _MetalSeam;
                else if (l.x < 2.0 || l.y < 2.0) col = _MetalHighlight;

                // Rivets: 2x2 light head with a dark shadow down-right, near each corner
                if (_MetalRivets > 0.5)
                {
                    float ox = l.x < P * 0.5 ? 4.0 : P - 6.0;
                    float oy = l.y < P * 0.5 ? 4.0 : P - 6.0;
                    float2 rel = l - float2(ox, oy);
                    if (rel.x >= 0.0 && rel.x <= 1.0 && rel.y >= 0.0 && rel.y <= 1.0)
                        col = _RivetColor;
                    else if (rel.x >= 1.0 && rel.x <= 2.0 && rel.y >= -1.0 && rel.y <= 0.0)
                        col = _MetalSeam;
                }
                return col;
            }

            // ---------- Water ripples ----------
            float ripple(float2 tp, float2 px)
            {
                float W = clamp(_RippleSpread, 2.0, 16.0);
                float cellSize = 2.0;
                float2 cid = floor(tp / cellSize);
                float period = lerp(3.0, 6.0, hash21(cid + 11.7)) / max(_RippleSpeed, 0.01);
                float cyc = _Time.y / period + hash21(cid + 3.1);
                float k = floor(cyc);
                float age = frac(cyc) / 0.35;
                if (age >= 1.0) return 0.0;

                float2 seed = cid + float2(k * 7.13, k * 3.71);
                float2 rnd = float2(hash21(seed + 5.2), hash21(seed + 9.9));
                float margin = (W + 3.0) / _PPU;
                float2 center = cid * cellSize + lerp(float2(margin, margin), float2(cellSize - margin, cellSize - margin), rnd);
                float2 cpx = floor(center * _PPU);

                float2 ct = floor(center);
                if (tileId(ct) != 0.0) return 0.0;
                float nearLand = (max(max(tileId(ct + float2(1,0)), tileId(ct - float2(1,0))), max(tileId(ct + float2(0,1)), tileId(ct - float2(0,1)))) > 0.0) ? 1.0 : 0.0;
                if (hash21(seed + 21.3) > lerp(_RippleOpen, _RippleShore, nearLand)) return 0.0;

                if (abs(px.y - cpx.y) > 0.5) return 0.0;
                float u = abs(px.x - cpx.x - 0.5);
                float e = 1.0 - (1.0 - age) * (1.0 - age);
                float s = floor(e * W);
                float fade = ceil((1.0 - age) * 3.0) / 3.0;
                if (abs(u - s) < 0.75) return fade;
                float behind = s - 0.5 - u;
                if (behind > 0.5 && behind <= _RippleTrail + 0.5) return 0.4 * fade * (1.0 - (behind - 1.0) / (_RippleTrail + 1.0));
                return 0.0;
            }

            // ---------- Water color ----------
            float4 waterColor(float2 tp, float2 px, float v1)
            {
                float topPx = _DepthTop * _PPU, sidePx = _DepthSide * _PPU;
                int maxUp = ((int)ceil(max(topPx, _BankShadowSize + 4.0 + _ShadowWobble + _EdgeLap)) + 3) / 4 * 4;
                int maxSide = (int)ceil(sidePx);

                // A) Any land close by? (open water skips the pixel marching)
                bool landNear = false;
                float2 bt = floor(tp);
                [loop] for (int ty = -1; ty <= 3; ty++)
                [loop] for (int tx = -3; tx <= 3; tx++)
                    if (tileId(bt + float2(tx, ty)) > 0.5) landNear = true;

                // B) Pixel distance to land: UP (top shore) and, if enabled, LEFT/RIGHT (sides). Bottom shore makes no band.
                float hitUp = 0.0, hitSide = 0.0, hitR = 0.0;
                if (landNear)
                {
                    hitUp = marchHit(tp, float2(0, 1), maxUp);
                    if (_SideShadowSize > 0.5) hitR = marchHit(tp, float2(1, 0), ((int)ceil(_SideShadowSize + 2.0 + _ShadowWobble * 2.0 + _EdgeLap) + 3) / 4 * 4);
                    if (maxSide > 0)
                    {
                        float hl = marchHit(tp, float2(-1, 0), maxSide), hr = marchHit(tp, float2(1, 0), maxSide);
                        hitSide = (hl > 0.5 && hr > 0.5) ? min(hl, hr) : max(hl, hr);
                    }
                }

                // dep: 0 at shore, 1 = end of shallow band, 99 = deep
                float dep = 99.0;
                if (hitUp > 0.5 && topPx > 0.5) dep = min(dep, hitUp / topPx);
                if (hitSide > 0.5 && sidePx > 0.5) dep = min(dep, hitSide / sidePx);
                dep += (vnoise(tp * 3.0) - 0.5) * 0.28;   // wavy band borders
                dep += (hash21(px) - 0.5) * 0.07;         // grainy band borders

                float4 col = _W2;
                if (dep < 1.0) col = _W1;
                if (dep < 0.4) col = _W0;

                // C) Bank shadow with an animated wobble: under land above (top shore) and left of land on its right (side shore)
                float shadowMask = 0.0;
                float wob = _Time.y * _WaveSpeed * 1.5;
                // Waterline rise and fall: water level moves up and down in whole pixels, out of step along the shore
                float lapT = floor((sin(_Time.y * _EdgeLapSpeed + vnoise(float2(px.x * 0.06, 3.0)) * 6.0) * 0.5 + 0.5) * _EdgeLap + 0.5);
                float lapS = floor((sin(_Time.y * _EdgeLapSpeed + vnoise(float2(px.y * 0.06, 8.0)) * 6.0) * 0.5 + 0.5) * _EdgeLap + 0.5);
                float size = _BankShadowSize + floor(hash21(float2(px.x, 77.7)) * 2.0) + floor(vnoise(float2(px.x * 0.3 + wob, 12.3)) * _ShadowWobble + 0.5) + lapT;
                if (_BankShadowSize > 0.5 && hitUp > 0.5)
                {
                    if (hitUp <= size || (hitUp <= size + 1.5 && frac((px.x + px.y) * 0.5) > 0.25)) { col = _BankShadow; shadowMask = 1.0; }
                }
                float sSize = _SideShadowSize + floor(vnoise(float2(px.y * 0.3 + wob, 5.5)) * _ShadowWobble + 0.5) + lapS;
                if (_SideShadowSize > 0.5 && hitR > 0.5)
                {
                    if (hitR <= sSize) { col = _BankShadow; shadowMask = 1.0; }
                }

                // D) Pixel row away from shore (0 = touching land)
                float row = floor(max(0.0, 0.5 - v1) * _PPU);

                // E) Light edge lines. The waterline is a light row on the WATER side of the dark bank strip
                //    (water -> light line -> dark bank face -> land), so the bank reads as standing above the water.
                //    It replaces the dithered row right under the strip. Top shore: under the top bank strip.
                //    Side shores: right of the side bank strip (water left of land), or touching the land if there is no strip.
                //    Never on a bottom shore.
                float lineRow = (_BankShadowSize > 0.5) ? floor(size) + 1.0 : 1.0 + lapT;
                float topEdge = (hitUp > 0.5 && abs(hitUp - lineRow) < 0.5) ? 1.0 : 0.0;
                float sideLineRow = (_SideShadowSize > 0.5) ? floor(sSize) + 1.0 : 0.0;
                float sideEdge = (sideLineRow > 0.5 && hitR > 0.5 && abs(hitR - sideLineRow) < 0.5) ? 1.0 : 0.0;
                float belowLand = (landNear && (landAt(tp - float2(0, 1.0 / _PPU)) || landAt(tp - float2(0, 2.0 / _PPU)))) ? 1.0 : 0.0;
                col = lerp(col, _EdgeColor, step(abs(row - lapS), 0.5) * _EdgeLine * (1.0 - belowLand) * (1.0 - shadowMask));
                col = lerp(col, _EdgeColor, sideEdge * _EdgeLine * (1.0 - belowLand));
                col = lerp(col, _EdgeColor, topEdge * _TopEdgeLine);

                // G) Ripples on top
                return lerp(col, _RippleColor, ripple(tp, px));
            }

            // ---------- Fragment ----------
            float4 terrainColor(Varyings i)
            {
                // Snap to the virtual pixel grid
                float2 tp = i.uv * _MapSize.xy;
                float2 px = floor(tp * _PPU);
                tp = px / _PPU;
                float pxi = 1.0 / _PPU;

                // 4 surrounding tiles
                float2 g = tp - 0.5, f = frac(g);
                float4 T = tiles(floor(g));
                float n = vnoise(tp * 2.5) - 0.5;

                // Land or water?
                float v1 = bilin((float4)(T >= 1.0), f) + n * _Wobble;
                bool isLand = v1 > 0.5;

                // Per-terrain masks
                float w1 = bilin((float4)(T == 1.0), f), w2 = bilin((float4)(T == 2.0), f);
                float w3 = bilin((float4)(T == 3.0), f);

                // Base color
                float4 col;
                if (isLand)
                {
                    if (w1 + w2 < 0.15 && w3 > 0.2) col = _C3;
                    else
                    {
                        float sc1 = w1 + (vnoise(tp * 2.5 + 17.3) - 0.5) * _Wobble * 0.7;
                        float sc2 = w2 + (vnoise(tp * 2.5 + 31.7) - 0.5) * _Wobble * 0.7;

                        // Pick the winning terrain (1 metal, 2 dirt)
                        if (sc2 > sc1) col = dirtColor(tp, px);
                        else col = metalColor(px);
                    }
                }
                else col = waterColor(tp, px, v1);

                // Grass overlay (only near grass tiles)
                if (any(T == 3.0))
                {
                    bool isSolid = grassAt(tp);
                    bool aboveG = grassAt(tp + float2(0, pxi));
                    float4 baseG = grassPatch(tp, px);

                    if (isSolid)
                    {
                        float4 gc = baseG;
                        bool plain = true;
                        if (!aboveG) { gc = _GrassLight; plain = false; }
                        else if (_ShadowSize >= 0.5)
                        {
                            float hS = hash21(float2(px.x, 41.3));
                            float spike = floor(hS * hS * (_ShadowSpike + 0.99));
                            float height = _ShadowSize + spike;
                            float dist = 99.0;
                            [loop] for (int k = 1; k <= 10; k++)
                            {
                                if (k > height + 0.01) break;
                                if (!grassAt(tp - float2(0, k * pxi))) { dist = k; break; }
                            }
                            if (dist <= height + 0.01)
                            {
                                bool isTip = (spike > 0.5) && (dist > height - 0.99);
                                gc = isTip ? lerp(baseG, _GrassDark, 0.5) : _GrassDark;
                                plain = false;
                            }
                        }
                        if (plain && _TuftDensity > 0.0)
                        {
                            float tf = tuft(px);
                            if (tf > 0.5) gc = (tf < 1.5) ? _TuftDark : _TuftLight;
                        }
                        col = gc;
                    }
                    else
                    {
                        // (1) Blades hanging down below the grass
                        float h1 = hash21(float2(px.x, 3.7));
                        float clump = 0.4 + 0.6 * vnoise(float2(px.x * 0.15, 4.2));
                        float bladeLen = min(floor(h1 * h1 * _BladeLength * (0.5 + clump) + 0.5), _BladeLength);
                        bool isHang = bladeLen >= 1.0 && grassAt(tp + float2(0, bladeLen * pxi));

                        // (2) Small nibs on the left/right sides
                        float hr1 = hash21(float2(px.y, 9.1)), hr2 = hash21(float2(px.y, 13.3));
                        float sxR = floor(hr1 * hr1 * 2.99), sxL = floor(hr2 * hr2 * 2.99);
                        bool isNib = (sxR >= 1.0 && grassAt(tp + float2(sxR * pxi, 0))) || (sxL >= 1.0 && grassAt(tp - float2(sxL * pxi, 0)));

                        // (3) Single light tips poking up above the top edge
                        float ht = hash21(float2(px.x, 21.9));
                        float tipLen = (ht > 1.0 - _TipChance) ? (hash21(float2(px.x, 5.5)) > 0.6 ? 2.0 : 1.0) : 0.0;
                        bool isTip2 = tipLen >= 1.0 && grassAt(tp - float2(0, tipLen * pxi));

                        if (isHang) col = _GrassDark;
                        else if (isTip2) col = _GrassLight;
                        else if (isNib) col = baseG;
                    }
                }
                return col;
            }

            // Applies the 2D lights (Light 2D components) to the terrain color.
            float4 frag(Varyings i) : SV_Target
            {
                float4 c = terrainColor(i);
                SurfaceData2D surfaceData;
                InputData2D inputData;
                InitializeSurfaceData(c.rgb, 1.0, surfaceData);
                InitializeInputData(i.uv, i.lightingUV, inputData);
                return CombinedShapeLightShared(surfaceData, inputData);
            }
            ENDHLSL
        }
    }
}