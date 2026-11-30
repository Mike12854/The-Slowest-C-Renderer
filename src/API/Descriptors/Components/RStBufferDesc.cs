// SPDX-License-Identifier: MPL-2.0

using API.Enums;

namespace API.Descriptors.Components;

/// <summary>
/// Beschreibt die Spezifikation eines neu anzulegenden GPU-Buffers (<c>readonly record struct</c>, 0 Byte GC-Overhead).
/// </summary>
/// <param name="SizeInBytes">GesamtgrÃ¶ÃŸe des Buffers in Bytes.</param>
/// <param name="StrideInBytes">GrÃ¶ÃŸe eines einzelnen Elements in Bytes (z. B. Vertex- oder Instanz-Stride; <c>0</c> fÃ¼r unstrukturierte/Constant-Buffer).</param>
/// <param name="Usage">Verwendungszweck auf der GPU (z. B. Vertex, Index, Constant, Structured).</param>
/// <param name="IsDynamic">
/// <c>true</c> fÃ¼r hÃ¤ufig per CPU aktualisierte Buffer (Host-Visible / Ring-Buffer-Pfad);
/// <c>false</c> fÃ¼r statische Daten im schnellen <c>DEVICE_LOCAL</c>-VRAM.
/// </param>
public readonly record struct RStBufferDesc(
    int SizeInBytes,
    int StrideInBytes,
    EBufferUsage Usage,
    bool IsDynamic);
