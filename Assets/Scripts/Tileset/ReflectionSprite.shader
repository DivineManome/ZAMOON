// Custom/ReflectionSprite
// Used by SpriteReflection.cs on the mirrored copies of characters.
// It only draws on pixels where Custom/SimpleTerrain draws METAL (tile ids 1 and 4, the gray floor),
// fades out the further it gets from the feet, and is lit by your Light 2D lights.
Shader "Custom/ReflectionSprite"
{
    Properties
    {
        _MainTex ("Sprite", 2D) = "white" {}
        _Color ("Reflection tint (alpha = strength)", Color) = (0.75, 0.85, 1, 0.45)
        _FadeLength ("Fade out length (world units below the feet)", Float) = 1.2
        [HideInInspector] _MirrorY ("Mirror Y (set by script)", Float) = 0
    }

    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" }

        Blend SrcAlpha OneMinusSrcAlpha, One OneMinusSrcAlpha
        Cull Off
        ZWrite Off

        Pass
        {
            Tags { "LightMode"="Universal2D" }

            HLSLPROGRAM
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/Shaders/2D/Include/Core2D.hlsl"

            #pragma vertex ReflectionVertex
            #pragma fragment ReflectionFragment

            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/Shaders/2D/Include/ShapeLightShared.hlsl"

            #pragma multi_compile_instancing
            #pragma multi_compile _ SKINNED_SPRITE

            struct Attributes
            {
                float3 positionOS : POSITION;
                float4 color      : COLOR;
                float2 uv         : TEXCOORD0;
                UNITY_SKINNED_VERTEX_INPUTS
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                half4  color      : COLOR;
                float2 uv         : TEXCOORD0;
                half2  lightingUV : TEXCOORD1;
                float2 posWS      : TEXCOORD2;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);

            // Map published by TerrainMap.cs
            TEXTURE2D(_TerrainMapTex);
            SAMPLER(sampler_TerrainMapTex);
            float4 _TerrainMapSize;   // xy = map size in tiles
            float4 _TerrainBL;        // xy = world position of the map's bottom-left corner
            float4 _TerrainParams;    // x = wobble, y = bottom wobble, z = pixels per tile

            CBUFFER_START(UnityPerMaterial)
                half4 _Color;
                float _FadeLength;
                float _MirrorY;
            CBUFFER_END

            Varyings ReflectionVertex(Attributes v)
            {
                Varyings o = (Varyings)0;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                UNITY_SKINNED_VERTEX_COMPUTE(v);

                SetUpSpriteInstanceProperties();
                v.positionOS = UnityFlipSprite(v.positionOS, unity_SpriteProps.xy);
                o.positionCS = TransformObjectToHClip(v.positionOS);
                o.posWS = TransformObjectToWorld(v.positionOS).xy;
                o.uv = v.uv;
                o.lightingUV = half2(ComputeScreenPos(o.positionCS / o.positionCS.w).xy);
                o.color = v.color * _Color * unity_SpriteColor;
                return o;
            }

            // ---------- Same terrain logic as SimpleTerrain.shader (kept identical on purpose) ----------
            float hash21(float2 p) { p = frac(p * float2(123.34, 456.21)); p += dot(p, p + 45.32); return frac(p.x * p.y); }

            float vnoise(float2 p)
            {
                float2 i = floor(p), f = frac(p);
                f = f * f * (3 - 2 * f);
                return lerp(lerp(hash21(i), hash21(i + float2(1,0)), f.x), lerp(hash21(i + float2(0,1)), hash21(i + float2(1,1)), f.x), f.y);
            }

            float tileId(float2 c)
            {
                c = clamp(c, 0, _TerrainMapSize.xy - 1);
                return round(SAMPLE_TEXTURE2D_LOD(_TerrainMapTex, sampler_TerrainMapTex, (c + 0.5) / _TerrainMapSize.xy, 0).r * 255.0);
            }

            float4 tiles(float2 c) { return float4(tileId(c), tileId(c + float2(1,0)), tileId(c + float2(0,1)), tileId(c + float2(1,1))); }
            float bilin(float4 v, float2 f) { return lerp(lerp(v.x, v.y, f.x), lerp(v.z, v.w, f.x), f.y); }

            bool grassAt(float2 p)
            {
                float2 g = p - 0.5;
                float4 t = (float4)(tiles(floor(g)) == 3.0);
                float gy = (t.z + t.w - t.x - t.y) * 0.5, gx = abs((t.y + t.w - t.x - t.z) * 0.5);
                bool bottomEdge = (gy > 0.0) && (gy > gx);
                float wob = _TerrainParams.x;
                return bilin(t, frac(g)) + (vnoise(p * 2.5) - 0.5) * (bottomEdge ? wob * _TerrainParams.y : wob) > 0.5;
            }

            // 1 where the terrain draws metal at this world position, else 0.
            float metalMask(float2 worldXY)
            {
                if (_TerrainMapSize.x < 0.5) return 0.0;      // no TerrainMap in the scene
                float ppu = _TerrainParams.z;
                float wob = _TerrainParams.x;

                float2 tp = worldXY - _TerrainBL.xy;
                if (tp.x < 0.0 || tp.y < 0.0 || tp.x >= _TerrainMapSize.x || tp.y >= _TerrainMapSize.y) return 0.0;

                tp = floor(tp * ppu) / ppu;                   // same virtual pixel grid as the terrain

                float2 g = tp - 0.5, f = frac(g);
                float4 T = tiles(floor(g));
                float n = vnoise(tp * 2.5) - 0.5;

                if (bilin((float4)(T >= 1.0), f) + n * wob <= 0.5) return 0.0;      // water

                float w1 = bilin((float4)(T == 1.0), f), w2 = bilin((float4)(T == 2.0), f), w3 = bilin((float4)(T == 3.0), f);
                if (w1 + w2 < 0.15 && w3 > 0.2) return 0.0;                          // plain grass

                float sc1 = w1 + (vnoise(tp * 2.5 + 17.3) - 0.5) * wob * 0.7;
                float sc2 = w2 + (vnoise(tp * 2.5 + 31.7) - 0.5) * wob * 0.7;
                if (sc2 > sc1) return 0.0;                                           // dirt

                if (grassAt(tp)) return 0.0;                                         // grass drawn over the metal
                return 1.0;
            }

            #include "Packages/com.unity.render-pipelines.universal/Shaders/2D/Include/CombinedShapeLightShared.hlsl"

            half4 ReflectionFragment(Varyings i) : SV_Target
            {
                half4 main = i.color * SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, i.uv);

                float fade = saturate(1.0 - (_MirrorY - i.posWS.y) / max(_FadeLength, 0.001));
                main.a *= metalMask(i.posWS) * fade;
                if (main.a <= 0.001) discard;

                SurfaceData2D surfaceData;
                InputData2D inputData;
                InitializeSurfaceData(main.rgb, main.a, surfaceData);
                InitializeInputData(i.uv, i.lightingUV, inputData);
                return CombinedShapeLightShared(surfaceData, inputData);
            }
            ENDHLSL
        }
    }
}
