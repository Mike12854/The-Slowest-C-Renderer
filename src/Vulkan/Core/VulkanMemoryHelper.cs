// SPDX-License-Identifier: MPL-2.0

using System;
using Silk.NET.Vulkan;

namespace Vulkan.Core;

/// <summary>
/// Hilfsklasse fÃ¼r GPU-Speicherabfragen und Memory-Type-Resolution auf dem ausgewÃ¤hlten <see cref="PhysicalDevice"/>.
/// (Hinweis: Identische Logik existiert auch direkt auf <see cref="VulkanContext.FindMemoryType"/> â€“
/// falls du irgendwann aufrÃ¤umst, kannst du eins von beiden einsparen.)
/// </summary>
internal static class VulkanMemoryHelper
{
    /// <summary>
    /// Ermittelt den ersten kompatiblen Vulkan-MemoryType-Index anhand der vom Treiber gelieferten
    /// <paramref name="typeFilter"/>-Bitmaske und den gewÃ¼nschten <paramref name="properties"/>
    /// (z. B. <c>DeviceLocalBit</c> fÃ¼r schnelles VRAM oder <c>HostVisibleBit | HostCoherentBit</c> fÃ¼r CPU-Uploads).
    /// </summary>
    public static uint FindMemoryType(VulkanContext context, uint typeFilter, MemoryPropertyFlags properties)
    {
        context.Api.GetPhysicalDeviceMemoryProperties(context.PhysicalDevice, out var memProperties);

        for (uint i = 0; i < memProperties.MemoryTypeCount; i++)
        {
            if ((typeFilter & (1u << (int)i)) != 0 &&
                (memProperties.MemoryTypes[(int)i].PropertyFlags & properties) == properties)
            {
                return i;
            }
        }

        throw new InvalidOperationException("Kein passender GPU-Speichertyp gefunden.");
    }
}