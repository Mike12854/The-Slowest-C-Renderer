// SPDX-License-Identifier: MPL-2.0

using API.Commands.Enums;

namespace API.Descriptors.Components;

/// <summary>
/// Beschreibt einen Texture-Sampler (Filterung, UV-Wrapping, Anisotropie und Mipmap-Bias)
/// (<c>readonly record struct</c>, 0 Byte GC-Overhead).
/// </summary>
/// <param name="Filter">Sampling-Filtermodus fÃ¼r Minification, Magnification und Mipmapping (Standard: <see cref="ETextureFilter.Anisotropic"/>).</param>
/// <param name="AddressU">Adressierungsmodus fÃ¼r die horizontale U-Koordinate.</param>
/// <param name="AddressV">Adressierungsmodus fÃ¼r die vertikale V-Koordinate.</param>
/// <param name="AddressW">Adressierungsmodus fÃ¼r die W-Koordinate (relevant bei <see cref="ETextureDimension.Texture3D"/>).</param>
/// <param name="MaxAnisotropy">Maximale anisotrope Filterstufe (typisch 1 bis 16; wird nur bei <see cref="ETextureFilter.Anisotropic"/> ausgewertet).</param>
/// <param name="MipLodBias">Verschiebung des berechneten Mipmap-Levels (negative Werte = schÃ¤rfer/mehr Aliasing, positive = unschÃ¤rfer).</param>
public readonly  record struct RStSamplerDesc(
    ETextureFilter Filter = ETextureFilter.Anisotropic,
    ETextureAddressMode AddressU = ETextureAddressMode.Wrap,
    ETextureAddressMode AddressV = ETextureAddressMode.Wrap,
    ETextureAddressMode AddressW = ETextureAddressMode.Wrap,
    int MaxAnisotropy = 16,
    float MipLodBias = 0.0f
)
{
    public static RStSamplerDesc DefaultLinear => new(ETextureFilter.Linear);
    public static RStSamplerDesc DefaultPoint => new(ETextureFilter.Point);
    public static RStSamplerDesc DefaultAnisotropic => new(ETextureFilter.Anisotropic);
}