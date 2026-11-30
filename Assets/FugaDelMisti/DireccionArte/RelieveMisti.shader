Shader "FugaDelMisti/Relieve ilustrado"
{
    Properties
    {
        _Color("Pigmento", Color) = (1,1,1,1)
        _Sombra("Sombra",Color) = (0.46,0.40,0.58,1)
        _Luz("Luz",Color) = (1.0,0.88,0.72,1)
        _Brillo("Emision",Range(0,1)) = 0
        _Entorno("Ambiente industrial",Range(0,2)) = 0
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "Queue"="Geometry" }
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            struct Vertice { float4 vertex : POSITION; float3 normal : NORMAL; };
            struct Datos { float4 pos : SV_POSITION; float3 normal : TEXCOORD0; float3 mundo : TEXCOORD1; };
            float4 _Color, _Sombra, _Luz;
            float _Brillo, _Entorno;
            Datos vert(Vertice v) {
                Datos o;
                o.pos=UnityObjectToClipPos(v.vertex);
                o.normal=UnityObjectToWorldNormal(v.normal);
                o.mundo=mul(unity_ObjectToWorld,v.vertex).xyz;
                return o;
            }
            fixed4 frag(Datos i) : SV_Target {
                float3 n=normalize(i.normal);
                float sol=saturate(dot(n, normalize(float3(-.62,.81,-.53)))*.77+.25);
                float3 tinta=_Color.rgb*lerp(_Sombra.rgb,_Luz.rgb,sol);
                if (_Entorno > .5) {
                    float paso=(_Entorno>1.5)?6.0:8.0;
                    float x=frac((i.mundo.x+.4)/paso+.5)*paso-paso*.5;
                    float3 d=float3(x,i.mundo.y-1.9,i.mundo.z-2.85);
                    float halo=1.0/(1.0+.46*dot(d,d));
                    tinta+=_Color.rgb*float3(1.30,.54,.16)*halo;
                }
                return fixed4(lerp(tinta,_Color.rgb,_Brillo),1);
            }
            ENDCG
        }
    }
}
