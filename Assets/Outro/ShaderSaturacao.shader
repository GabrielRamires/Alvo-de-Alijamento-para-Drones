Shader "Custom/ShaderFPV"
{
    Properties
    {
        _MainTex ("Textura", 2D) = "white" {}
        _Saturation ("Saturacao", Range(0, 2)) = 1.0
        _Brightness ("Brilho", Range(0, 3)) = 1.0
        _Contrast ("Contraste", Range(0, 3)) = 1.0
        _Gamma ("Gama", Range(0.5, 2.5)) = 1.0
        _Sharpness ("Nitidez", Range(0, 2)) = 0.0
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
            float4 _MainTex_TexelSize; // Para nitidez
            float _Saturation;
            float _Brightness;
            float _Contrast;
            float _Gamma;
            float _Sharpness;

            v2f vert (appdata_t v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.texcoord = v.texcoord;
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                fixed4 col = tex2D(_MainTex, i.texcoord);

                // --- Nitidez (Sharpening) ---
                if (_Sharpness > 0.01)
                {
                    float2 texel = _MainTex_TexelSize.xy;
                    // Pega os vizinhos
                    fixed4 colN = tex2D(_MainTex, i.texcoord + float2(0, texel.y));
                    fixed4 colS = tex2D(_MainTex, i.texcoord - float2(0, texel.y));
                    fixed4 colE = tex2D(_MainTex, i.texcoord + float2(texel.x, 0));
                    fixed4 colW = tex2D(_MainTex, i.texcoord - float2(texel.x, 0));
                    
                    fixed4 blur = (colN + colS + colE + colW) * 0.25;
                    col.rgb = col.rgb + (col.rgb - blur.rgb) * _Sharpness;
                }

                // --- Brilho ---
                col.rgb *= _Brightness;

                // --- Contraste ---
                col.rgb = (col.rgb - 0.5) * _Contrast + 0.5;

                // --- Gama (clareia sombras) ---
                col.rgb = pow(col.rgb, _Gamma);

                // --- Saturação ---
                float lum = dot(col.rgb, float3(0.299, 0.587, 0.114));
                col.rgb = lerp(lum, col.rgb, _Saturation);

                return col;
            }
            ENDCG
        }
    }
}