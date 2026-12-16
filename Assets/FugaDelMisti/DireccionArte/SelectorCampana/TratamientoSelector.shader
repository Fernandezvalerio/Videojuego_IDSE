Shader "Hidden/FugaDelMisti/TratamientoSelector"
{
    Properties { _MainTex ("Imagen", 2D) = "white" {} }
    SubShader
    {
        ZTest Always Cull Off ZWrite Off
        Pass
        {
            CGPROGRAM
            #pragma vertex vert_img
            #pragma fragment frag
            #include "UnityCG.cginc"
            sampler2D _MainTex;
            float4 _Recorte;
            float _Logos;

            half4 frag(v2f_img input) : SV_Target
            {
                float2 uv = _Recorte.xy + input.uv * _Recorte.zw;
                half4 centro = tex2D(_MainTex, uv);
                if (_Logos > .5)
                {
                    half minimo = min(centro.r, min(centro.g, centro.b));
                    centro.a = 1 - smoothstep(.74, .94, minimo);
                    return centro;
                }
                float2 d = .0028 * _Recorte.zw;
                half4 color = centro * .25;
                color += .125 * (tex2D(_MainTex, uv + float2(d.x, 0)) +
                    tex2D(_MainTex, uv - float2(d.x, 0)) +
                    tex2D(_MainTex, uv + float2(0, d.y)) +
                    tex2D(_MainTex, uv - float2(0, d.y)));
                color += .0625 * (tex2D(_MainTex, uv + d) + tex2D(_MainTex, uv - d) +
                    tex2D(_MainTex, uv + float2(d.x, -d.y)) +
                    tex2D(_MainTex, uv + float2(-d.x, d.y)));
                return half4(color.rgb, 1);
            }
            ENDCG
        }
    }
}
