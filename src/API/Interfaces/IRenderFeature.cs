// SPDX-License-Identifier: MPL-2.0

using System;
using API.Components;

namespace API.Interfaces;

/// <summary>
/// Erweiterungspunkt fÃ¼r optionale Render-PÃ¤sse (Schatten, PostFX, oder ein Raytracing-FPS-Vernichter).
/// Wer hier Fehler einbaut, fliegt ohne Auffangnetz direkt aus der Kurve.
/// </summary>
public interface IRenderFeature : IDisposable
{
    /// <summary>
    /// Einmalige Einrichtung im Coldpath (erstellt benÃ¶tigte RenderTargets, Shader, Pipelines und Buffer auf dem <paramref name="device"/>).
    /// </summary>
    void Initialize(IRenderDevice device);

    /// <summary>
    /// FÃ¼hrt den Render-Pass pro Frame im Hotpath aus (liest Inputs aus <paramref name="context"/> wie z. B. <c>SceneColorTexture</c> und zeichnet das Ergebnis).
    /// </summary>
    void Execute(IRenderDevice device, in RStFrameContext context);
}