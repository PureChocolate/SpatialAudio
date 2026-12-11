#version 330 core
layout(location = 0) in vec2 aLocal;
layout(location = 1) in float aAngle;
layout(location = 2) in float aLength;
layout(location = 3) in float aEar;
uniform float uAspect;
uniform float uInnerRadius;
uniform float uBarSpan;
uniform float uAngularWidth;
uniform vec3 uColorL;
uniform vec3 uColorR;
out vec3 vColor;
void main()
{
	float r = uInnerRadius + aLocal.y * aLength * uBarSpan;
	float w = aLocal.x * r * uAngularWidth;

	vec2 dir = vec2(cos(aAngle), sin(aAngle));
	vec2 perp = vec2(-dir.y, dir.x);

	vec2 world = dir * r + perp * w;
	gl_Position = vec4(world.x / uAspect, world.y, 0.0, 1.0);

	vColor = mix(uColorL, uColorR, aEar);
}