Shader "Hidden/AdvancedBillboardCreator/NormalCapture_Universal"
{
    SubShader
    {
        // Removed RenderPipeline tag so it compiles universally without URP checks
        Tags { "RenderType"="Opaque" }
        
        Pass
        {
            Name "NormalCapturePass"
            ZWrite On
            Cull Back

            // Using standard CGPROGRAM to completely bypass URP package paths
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            // This include is universally available in all Unity versions/pipelines
            #include "UnityCG.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
                float3 normal : NORMAL;
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float3 normalVS : TEXCOORD0; // View Space Normal
            };

            v2f vert(appdata v)
            {
                v2f o;
                
                // 1. Standard Object to Clip Space position
                o.pos = UnityObjectToClipPos(v.vertex);

                // 2. Transform normal from Object Space directly to View Space.
                // UNITY_MATRIX_IT_MV (Inverse Transpose Model-View) is automatically 
                // bound by Unity in all pipelines.
                o.normalVS = normalize(mul((float3x3)UNITY_MATRIX_IT_MV, v.normal));

                return o;
            }

       half4 frag(v2f i) : SV_Target
{
    float3 normalVS = normalize(i.normalVS);
    
    // Encode [-1, 1] range to [0, 1] color range
    return half4(normalVS * 0.5 + 0.5, 1.0);
}
            ENDCG
        }
    }
    Fallback Off
}