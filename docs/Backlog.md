# BitEngine — Backlog

---

## Epic 1 — OpenTK Learn (do this first, everything in Sandbox)
> Goal: understand OpenGL before abstracting it.
> Source: https://opentk.net/learn/chapter1/index.html

- [ ] Open a window with OpenTK GameWindow
- [ ] Clear screen color each frame (GL.Clear)
- [ ] Write + compile a vertex and fragment shader (GLSL)
- [ ] Upload a triangle via VBO/VAO and draw it
- [ ] Add indices (EBO) and draw a quad
- [ ] Add a texture (load PNG, upload to GPU, sample in shader)
- [ ] Add MVP matrix (Model/View/Projection) uniforms
- [ ] Render a rotating textured cube with depth test
- [ ] Add a perspective camera (FOV, near, far)

While doing this:
- [ ] Identify which GL calls belong in `BitEngine.OpenTK/Rendering`
- [ ] Identify which math/camera logic belongs in `BitEngine.Core`

---

## Epic 2 — Core ECS
> `BitEngine.Core` + `BitEngine.Runtime`

- [ ] `Entity` (readonly record struct, int Id)
- [ ] `ComponentStore<T>` (sparse-set: sparse int[], dense T[], dense int[])
- [ ] `World` (CreateEntity, DestroyEntity, Add/Get/Has/Remove, Query)
- [ ] `ISystem`, `IFixedSystem`, `IRenderSystem` interfaces
- [ ] `SystemScheduler` (AddUpdate, AddFixed, AddRender, runs in order)
- [ ] `EngineLoop` (fixed accumulator + variable update + render call)
- [ ] Built-in components: `Transform`, `Camera`, `RenderMesh`, `RigidBody`, `Collider`, `AudioSource`, `SceneTag`

---

## Epic 3 — Platform + OpenTK wiring
> `BitEngine.OpenTK`

- [ ] `OpenTkHost` wraps GameWindow, calls `EngineLoop.Tick` each frame
- [ ] `OpenTkHostOptions` (title, width, height, vsync)
- [ ] `OpenTkInput : IInput` (KeyboardState + MouseState)
- [ ] Move triangle/cube GL code from Epic 1 Sandbox → `OpenTkRenderer : IRenderer`
- [ ] `IRenderer` surface: `BeginFrame`, `EndFrame`, `DrawMesh`, `UploadMesh`, `UploadTexture`, `SetLight`

---

## Epic 4 — Asset loading
> `BitEngine.Runtime`

- [ ] `GltfModelLoader` loads `.gltf`/`.glb` → engine mesh data → `MeshHandle` via `IRenderer`
- [ ] `IAssetLoader`: `LoadMesh(path)`, `LoadTexture(path)`, `LoadSound(path)`
- [ ] Load + render a real glTF model in Sandbox
- [ ] Resources:
  - glTF spec: https://registry.khronos.org/glTF/specs/2.0/glTF-2.0.html
  - glTF2Loader (C#): https://github.com/KhronosGroup/glTF-CSharp-Loader

---

## Epic 5 — Rendering systems
> `BitEngine.Core` systems + `BitEngine.OpenTK` renderer

- [ ] `RenderSystem : IRenderSystem` — queries `{Transform, RenderMesh}`, builds draw calls
- [ ] Camera system: `CameraMath.BuildView` + `BuildProjection`, upload as UBO/uniforms
- [ ] Basic lighting: `DirectionalLight` + `PointLight` structs, passed as uniforms
- [ ] Diffuse shading (Lambert) in GLSL fragment shader
- [ ] Optional: Blinn-Phong specular

---

## Epic 6 — Audio
> `BitEngine.OpenTK`

- [ ] `OpenAlAudio : IAudio` (load WAV/OGG, Play, SetListener)
- [ ] 3D positional audio (OpenAL source position)
- [ ] `AudioSystem : ISystem` — syncs `AudioSource` component position with OpenAL
- [ ] Resources:
  - OpenTK OpenAL bindings: https://opentk.net/api/OpenTK.Audio.OpenAL.html
  - NVorbis (OGG): https://github.com/NVorbis/NVorbis

---

## Epic 7 — Input + camera controller
> Sandbox + Core

- [ ] `IInput`: `IsKeyDown(Key)`, `MouseDelta()`, `IsMouseButtonDown(MouseButton)`
- [ ] `OpenTkInput` implementation
- [ ] `FlyCameraSystem : ISystem` (WASD + mouse look, modifies Transform + Camera entity)

---

## Epic 8 — Scene loading
> `BitEngine.Runtime`

- [ ] Define scene file format (JSON: entity list + component values)
- [ ] `SceneSerializer`: JSON file → `Scene` object
- [ ] `SceneLoader`: `Scene` → entities in `World` (with `SceneTag`)
- [ ] Load `main.scene` in Sandbox at startup
- [ ] Scene switch: `Unload(name)` + `Load(newScene)`

---

## Epic 9 — Physics (designed to swap)
> `BitEngine.Core` (abstractions only at first)

- [ ] `IPhysicsWorld`: `Step(float dt)`, `AddBody`, `RemoveBody`, `GetBodyState`
- [ ] `IRigidBody`, `ICollider` interfaces
- [ ] `PhysicsSystem : IFixedSystem` — calls `IPhysicsWorld.Step`, writes back to `Transform`
- [ ] Starter: simple gravity + AABB (in `BitEngine.Runtime`)
- [ ] Later swap: BEPUphysics v2 adapter (separate project `BitEngine.Physics.Bepu`)
  - BEPUphysics v2: https://github.com/bepu/bepuphysics2

---

## Epic 10 — Open world / chunk streaming
> `BitEngine.Core` + `BitEngine.Runtime`

- [ ] `ChunkCoord` + `ChunkMath` (world position → chunk coord)
- [ ] `ChunkTag` component (marks which chunk an entity belongs to)
- [ ] `IChunkRepository`: `LoadChunkAsync`, `SaveChunkAsync`, `ChunkExists`
- [ ] `FileChunkRepository` (reads `.chunk` files from disk)
- [ ] `ChunkManager`: async load, sync entity creation, unload by radius
- [ ] Wire `ChunkManager.Update(playerPos)` + `ApplyPendingLoads()` in game loop

---

## Epic 11 — "First real scene"
> Sandbox

- [ ] Load a glTF level model
- [ ] Free-fly camera (WASD + mouse look)
- [ ] At least one point light
- [ ] At least one audio source
- [ ] Basic collision (AABB)