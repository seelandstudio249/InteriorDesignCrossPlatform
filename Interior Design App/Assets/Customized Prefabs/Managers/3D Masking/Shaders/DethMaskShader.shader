Shader "Custom/DepthMask"
{
    SubShader
    {
        Tags { "RenderType" = "Opaque" "Queue" = "Geometry-1" }
        ColorMask 0
        ZWrite On
        ZTest LEqual
        Pass {}
    }
}
