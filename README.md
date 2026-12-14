[🇬🇧 English](README.md) | [🇩🇪 Deutsch](README_DE.md)

# SlowestRenderer 🐢

An ultra-lean, data-oriented low-level renderer written in modern C# — inspired by the philosophy behind **BepuPhysics**.

No bloated scene graph. No built-in asset loader. No GC garbage in the render loop. You provide raw buffers, handles, and shaders through a direct API — **SlowestRenderer** just paints pixels.

## Why "SlowestRenderer"?

Because understatement is everything. Under the hood, the hotpath runs completely free of heap allocations (`Span<T>`, `Unsafe`, `structs`), without LINQ, and without babysitting. Make a mistake, and your app crashes immediately and honestly.

### Benchmarks (RTX 3090 | Vulkan Multithreaded | 8 Worker Threads)

- **27,000 Cubes** (30 × 30 × 30 instances): **~750 FPS** (0.33 ms)
- **300,763 Cubes** (67 × 67 × 67 instances, 3.6M triangles): **~184 FPS** (5.44 ms — hardware rasterizer bound)
- **CPU Usage:** **2–4 %** per core

## Features & Architecture

- **Vulkan 1.3 Core RHI:** Dynamic rendering, `Synchronization2`, bindless descriptors, resizable-BAR ring arena allocator, and lock-free multithreaded command recording.
- **Modular `IRenderFeature` System:** Plug in self-contained rendering passes like **Directional Shadows** and **FXAA** in explicit priority order without touching the core.
- **Zero-Asset Philosophy:** You control how meshes, textures, or world data are loaded. The renderer only consumes raw buffers, handles, and shaders.
- **UI & Engine Ready:** Embeds cleanly into **Avalonia UI** via `NativeControlHost` for high-speed 3D viewports, CAD tools, or real-time dashboards.
- **Backends & Platforms:**
  - ✅ **Vulkan 1.3** (Windows Win32, Linux X11 & Wayland)
  - 🚧 **OpenGL / DirectX** (Currently throws a highly performant `NotImplementedException` at 0% CPU usage)
  - ❌ **macOS** (No budget for bitten fruit — PRs for `VK_EXT_metal_surface` are welcome)

## Render Loop Example

```csharp
// 1. Compose features in priority order (Core stays completely untouched)
var featureDevice = new FeatureRenderDevice(vkDevice);
featureDevice.AddFeature(new DirectionalShadowFeature(2048));
featureDevice.AddFeature(new FxaaFeature());

// 2. Record & dispatch multithreaded render commands with zero GC allocations
shadowFeature.Execute(device, in frameContext);

device.BeginRenderPass(scenePass);
renderDispatcher.Dispatch(device, usedCommands, threadDispatcher);
device.EndRenderPass();

fxaaFeature.Execute(device, in frameContext);
device.EndFrame();
```

See [`Samples/Sandbox`](Samples/Sandbox) for the full 300,763-cube multithreaded demo.

## License

Licensed under **MPL-2.0**.
