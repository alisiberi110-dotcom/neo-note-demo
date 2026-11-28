
Shader "Custom/URP/Line Width Gradient"
{
    Properties
    {
        [NoScaleOffset] _GradientTex ("Gradient Texture", 2D) = "white" {}

        _GradientOffset ("Gradient Offset", Range(-1, 1)) = 0
        _GradientScale ("Gradient Scale", Range(0.1, 3)) = 1

        _MainTex ("Texture", 2D) = "white" {}
        _Opacity ("Opacity", Range(0, 1)) = 1
    }

    SubShader
    {
        Tags
        {
            "RenderPipeline" = "UniversalPipeline"
            "Queue" = "Transparent"
            "RenderType" = "Transparent"
        }

        Pass
        {
            Name "LineWidthGradient"
            Tags { "LightMode" = "SRPDefaultUnlit" }

            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Cull Off

            HLSLPROGRAM

            #pragma vertex vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
                float4 color : COLOR;
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                float4 color : COLOR;
            };

            CBUFFER_START(UnityPerMaterial)
                float _GradientOffset;
                float _GradientScale;
                float _Opacity;
                float4 _MainTex_ST;
            CBUFFER_END

            TEXTURE2D(_GradientTex);
            SAMPLER(sampler_GradientTex);

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);

            Varyings vert(Attributes IN)
            {
                Varyings OUT;

                OUT.positionHCS =
                    TransformObjectToHClip(IN.positionOS.xyz);

                OUT.uv = IN.uv;
                OUT.color = IN.color;

                return OUT;
            }

            half4 frag(Varyings IN) : SV_Target
            {
                float t = saturate(
                    (IN.uv.y - 0.5) * _GradientScale
                    + 0.5 + _GradientOffset
                );

                half4 gradient = SAMPLE_TEXTURE2D(
                    _GradientTex,
                    sampler_GradientTex,
                    float2(t, 0.5)
                );

                float2 uv = TRANSFORM_TEX(IN.uv, _MainTex);

                half4 texColor = SAMPLE_TEXTURE2D(
                    _MainTex,
                    sampler_MainTex,
                    uv
                );

                gradient *= texColor;
                gradient *= IN.color;
                gradient.a *= _Opacity;

                return gradient;
            }

            ENDHLSL
        }
    }

    FallBack Off
}
