#version 330 core
in vec3 aPosition;

void main()
{
    vec3 newPosition = aPosition * - 1.f;

    gl_Position = vec4(newPosition, 1.0f);
}