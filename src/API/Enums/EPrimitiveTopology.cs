// SPDX-License-Identifier: MPL-2.0

namespace API.Enums;

/// <summary>
/// Legt fest, wie die GPU aufeinanderfolgende Vertices/Indices zu geometrischen Primitiven zusammensetzt.
/// </summary>
public enum EPrimitiveTopology : byte
{
    TriangleList = 0, // Je 3 Vertices/Indices bilden ein unabhÃ¤ngiges Dreieck (Standard fÃ¼r 3D-Meshes)
    LineList     = 1, // Je 2 Vertices/Indices bilden eine unabhÃ¤ngige Linie (ideal fÃ¼r Debug-Wireframes, Gizmos, Raycasts)
    PointList    = 2  // Jeder Vertex wird als einzelner Punkt gerendert (z. B. fÃ¼r Partikel oder Punktwolken)
}