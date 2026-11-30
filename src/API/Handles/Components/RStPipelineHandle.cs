// SPDX-License-Identifier: MPL-2.0

namespace API.Handles.Components;

/// <summary>
/// Typsicherer 8-Byte-Handle fÃ¼r einen Grafik-Pipeline-State (PSO) (<c>Index</c> + <c>Generation</c>, 0 Byte GC-Overhead).
/// SchÃ¼tzt durch den GenerationszÃ¤hler zuverlÃ¤ssig vor Use-After-Free-Zugriffen auf bereits freigegebene Slots.
/// </summary>
/// <param name="Index">1-basierter Slot-Index im internen Resource-Pool (<c>0</c> = ungÃ¼ltig).</param>
/// <param name="Generation">GenerationszÃ¤hler des Slots zur Erkennung veralteter Handles.</param>
public readonly record struct RStPipelineHandle(int Index, int Generation)
{
    /// <summary>Gibt <c>true</c> zurÃ¼ck, wenn der Handle auf einen gÃ¼ltigen Pool-Slot verweist (<c>Index &gt; 0</c>).</summary>
    public bool IsValid => Index > 0;

    /// <summary>ReprÃ¤sentiert einen ungÃ¼ltigen/leeren Pipeline-Handle (<c>default</c>).</summary>
    public static readonly RStPipelineHandle Invalid = default;
}
