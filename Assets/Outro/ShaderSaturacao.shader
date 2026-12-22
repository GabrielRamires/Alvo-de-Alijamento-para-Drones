Shader "Custom/ShaderFPV"
{
    Properties
    {
        _MainTex ("Textura", 2D) = "white" {}
        _Saturation ("Saturacao", Range(0, 2)) = 1.0
        _Brightness ("Brilho", Range(0, 3)) = 1.0
        _Contrast ("Contraste", Range(0, 3)) = 1.0
        _Gamma ("Gama", Range(0.5, 2.5)) = 1.0
        _Sharpness ("Nitidez", Range(0, 3)) = 0.0
        _Shadows ("Sombras", Range(-1, 1)) = 0.0
        _Highlights ("Realces", Range(-1, 1)) = 0.0
        _Zoom ("Zoom", Range(1, 4)) = 1.0
        [HideInInspector] _ZoomCenter ("Centro do Zoom", Vector) = (0.5, 0.5, 0, 0)
        [HideInInspector] _TexelSize ("Texel Size", Vector) = (0, 0, 0, 0)
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" }
        Cull Off
        Lighting Off
        ZWrite Off
        Fog { Mode Off }
        Blend SrcAlpha OneMinusSrcAlpha

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct appdata_t { float4 vertex : POSITION; float2 texcoord : TEXCOORD0; };
            struct v2f { float4 vertex : SV_POSITION; float2 texcoord : TEXCOORD0; };

            sampler2D _MainTex;
            float4 _MainTex_TexelSize;
            float4 _TexelSize;
            float _Saturation;
            float _Brightness;
            float _Contrast;
            float _Gamma;
            float _Sharpness;
            float _Shadows;
            float _Highlights;
            float _Zoom;
            float4 _ZoomCenter;

            v2f vert (appdata_t v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.texcoord = v.texcoord;
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                // --- Zoom Digital seguindo o ponto indicado ---
                float z = max(_Zoom, 1.0);
                float2 center = saturate(_ZoomCenter.xy);
                float2 uv = (i.texcoord - center) / z + center;

                fixed4 col = tex2D(_MainTex, uv);

                // --- Nitidez (Sharpening) ---
                if (_Sharpness > 0.001)
                {
                    float2 texel = (_TexelSize.x > 0.0) ? _TexelSize.xy : _MainTex_TexelSize.xy;

                    fixed3 n  = tex2D(_MainTex, uv + float2(0, texel.y)).rgb;
                    fixed3 s  = tex2D(_MainTex, uv - float2(0, texel.y)).rgb;
                    fixed3 e  = tex2D(_MainTex, uv + float2(texel.x, 0)).rgb;
                    fixed3 w  = tex2D(_MainTex, uv - float2(texel.x, 0)).rgb;
                    fixed3 ne = tex2D(_MainTex, uv + float2(texel.x, texel.y)).rgb;
                    fixed3 nw = tex2D(_MainTex, uv + float2(-texel.x, texel.y)).rgb;
                    fixed3 se = tex2D(_MainTex, uv + float2(texel.x, -texel.y)).rgb;
                    fixed3 sw = tex2D(_MainTex, uv + float2(-texel.x, -texel.y)).rgb;

                    fixed3 blur = (n + s + e + w + ne + nw + se + sw) * 0.125;
                    col.rgb += (col.rgb - blur) * _Sharpness;
                }

                // --- Brilho ---
                col.rgb *= _Brightness;

                // --- Contraste ---
                col.rgb = (col.rgb - 0.5) * _Contrast + 0.5;

                // --- Gama ---
                col.rgb = pow(max(col.rgb, 0.0), _Gamma);

                // --- Sombras e Realces ---
                float lumBase = dot(saturate(col.rgb), float3(0.299, 0.587, 0.114));
                float shadowMask = pow(1.0 - lumBase, 2.0);
                float highlightMask = pow(lumBase, 2.0);

                col.rgb += shadowMask * _Shadows * 0.45;
                col.rgb += highlightMask * _Highlights * 0.45;

                // --- Saturação ---
                float lum = dot(col.rgb, float3(0.299, 0.587, 0.114));
                col.rgb = lerp(lum, col.rgb, _Saturation);

                col.rgb = saturate(col.rgb);
                return col;
            }
            ENDCG
        }
    }
}