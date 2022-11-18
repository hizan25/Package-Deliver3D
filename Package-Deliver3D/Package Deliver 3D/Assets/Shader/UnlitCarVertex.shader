Shader "Unlit/CarVertex" {
	Properties {
		_Color ("Color", Vector) = (1,0.5501839,0,1)
		_GlowIntensity ("Glow Intensity", Range(1, 5)) = 1
		_Smoothness ("Smoothness", Range(0, 1)) = 0
		_Metallic ("Metallic", Range(0, 1)) = 0
		_RimWidth ("Rim Width", Range(0.2, 20)) = 3
		_RimGlow ("Rim Glow Multiplier", Range(0, 9)) = 1
		_RimSmoothWidth ("Rim Smooth Width", Range(0.2, 20)) = 3
		_RimSmoothGlow ("Rim Smooth Glow Multiplier", Range(0, 9)) = 1
	}
	
	//DummyShaderTextExporter
	SubShader{
		Tags { "RenderType" = "Opaque" }
		LOD 200
		CGPROGRAM
#pragma surface surf Standard fullforwardshadows
#pragma target 3.0
		sampler2D _MainTex;
		struct Input
		{
			float2 uv_MainTex;
		};
		void surf(Input IN, inout SurfaceOutputStandard o)
		{
			fixed4 c = tex2D(_MainTex, IN.uv_MainTex);
			o.Albedo = c.rgb;
		}
		ENDCG
	}
	Fallback "Diffuse"
	//CustomEditor "ASEMaterialInspector"
}