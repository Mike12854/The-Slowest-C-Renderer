// SPDX-License-Identifier: MPL-2.0

namespace API.Commands.Enums;

/// <summary>
/// Bitmaske fÃ¼r die Verwendungszwecke einer Textur auf der GPU (bestimmt Vulkan Usage Flags,
/// DirectX Bind Flags und interne Layout-Transitions).
/// </summary>
[Flags]
public enum ETextureFlags : byte
{
    None = 0,
    ShaderResource = 1 << 0, // Standard fÃ¼r Texturen im Shader
    RenderTarget = 1 << 1,   // Color Attachment (Offscreen / G-Buffer)
    DepthStencil = 1 << 2,   // Depth / Stencil Buffer
    UnorderedAccess = 1 << 3 // Compute Shader Read/Write (UAV / Storage Image)
}