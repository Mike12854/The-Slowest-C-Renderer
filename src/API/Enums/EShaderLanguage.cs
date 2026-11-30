// SPDX-License-Identifier: MPL-2.0

namespace API.Enums;

/// <summary>
/// Gibt die Quellsprache eines Shaders fÃ¼r die Runtime-Kompilierung (z. B. via Shaderc / DXC) an.
/// </summary>
public enum EShaderLanguage : byte
{
    GLSL, // OpenGL Shading Language (liegt hier aktuell noch als Dekoration rum â€“ wird intern noch nicht kompiliert)
    HLSL  // High-Level Shading Language (aktueller Standard-Pfad fÃ¼r Shader-Quellcode -> SPIR-V / DXIL)
}