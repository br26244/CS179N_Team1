Shader "Custom/GhostTrail"
{
    Properties
    {
        _MainTex    ("Texture",     2D)          = "white" {}
        _GhostColor ("Ghost Color", Color)       = (1.0, 1.0, 1.0, 1.0)
        Fade        ("Fade",        Range(0, 1)) = 1.0
        VertexDistortion ("Vertex Distortion", Float) = 0.0
    }

    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent" }

        Pass
        {
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Cull Back

            CGPROGRAM
            #pragma vertex   vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv     : TEXCOORD0;
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float2 uv  : TEXCOORD0;
            };

            sampler2D _MainTex;
            fixed4    _GhostColor;
            float     Fade;
            float     VertexDistortion;

            v2f vert(appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv  = v.uv;
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                fixed4 col = tex2D(_MainTex, i.uv) * _GhostColor;
                col.a *= Fade;
                return col;
            }
            ENDCG
        }
    }
}
