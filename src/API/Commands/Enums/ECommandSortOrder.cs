// SPDX-License-Identifier: MPL-2.0

namespace API.Commands.Enums;

/// <summary>
/// Bestimmt die AusfÃ¼hrungsreihenfolge innerhalb desselben SortKey-Buckets (teuer -> billig -> Draw).
/// </summary>
public enum ECommandSortOrder : byte
{
    SetPipeline       = 0,
    SetConstantBuffer = 1,
    SetTexture        = 2,
    SetPushConstants  = 3,
    Draw              = 4
}