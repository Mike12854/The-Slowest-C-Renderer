// SPDX-License-Identifier: MPL-2.0

namespace API.Enums;

/// <summary>
/// Auswahl des zugrunde liegenden Low-Level-Grafik-Backends.
/// </summary>
public enum EGraphicsBackend : byte
{
    Vulkan,     // Vulkan 1.3 Only (Dynamic Rendering / Synchronization2) â€“ keine RÃ¼ckwÃ¤rtskompatibilitÃ¤t fÃ¼r Museums-Hardware!
    Direct3D12, // Geplant fÃ¼r Windows-Systeme => steht noch aus (wirft aktuell hochperformant NotImplementedException).
    OpenGL4_5,  // Nutzt Direct State Access (DSA) und unterstÃ¼tzt GPUs ab 2014 => steht noch aus.
    OpenGL4_6,  // UnterstÃ¼tzung fÃ¼r SPIR-V und geringeren CPU-Overhead (ab 2017) => steht noch aus.
    Metal       // Apple-spezifische API. Kann von uns nicht getestet werden, weil wir kein Apple-System haben (und lieber Gold kaufen)!
}