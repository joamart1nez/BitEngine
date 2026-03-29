# BitEngine — Backlog

---

## Epic 1 — OpenTK Learn (do this first, everything in Sandbox)
> Goal: understand OpenGL before abstracting it.
> Source: https://opentk.net/learn/chapter1/index.html
> Extra reference: https://learnopengl.com/Getting-started/OpenGL

### 1.1 — Open a window
- [x] Open a window with OpenTK GameWindow
- [x] Clear screen with a solid color each frame (GL.Clear)
- [x] Handle window resize correctly (viewport adjustment)

**Checkpoints:**
- [x] Change the clear color every second using elapsed time (animated background)
- [x] Print window width and height to console on every resize event
- [x] Make the window title show the current FPS

---

### 1.2 — First triangle
> Source: https://learnopengl.com/Getting-started/Hello-Triangle

- [x] Write a minimal vertex shader (GLSL)
- [x] Write a minimal fragment shader (GLSL)
- [x] Upload a triangle via VBO + VAO and draw it

**Checkpoints:**
- [x] Flip the triangle upside down by only modifying the vertex shader
- [x] Make the triangle output a single hardcoded color from the fragment shader

---

### 1.3 — Shaders
> Source: https://learnopengl.com/Getting-started/Shaders

- [x] Pass color as a vertex attribute (not hardcoded in shader)
- [x] Pass data from vertex shader to fragment shader via `out`/`in`
- [x] Use a `uniform` to control color from C# code

**Checkpoints:**
- [x] Draw a triangle where each vertex has a different color and they blend automatically
- [x] Make the triangle color change over time using a `uniform float uTime`
- [x] Control the triangle's opacity from C# by passing a `uniform float uAlpha`
- [ ] Shift the triangle's position on screen using a `uniform vec2 uOffset` without touching the VBO

---

### 1.4 — Textures
> Source: https://learnopengl.com/Getting-started/Textures

- [x] Load a PNG file (StbImageSharp)
- [x] Upload it to the GPU as an OpenGL texture
- [x] Sample the texture in the fragment shader
- [x] Draw a textured quad (2 triangles + EBO)

**Checkpoints:**
- [ ] Flip the texture vertically in the shader using `vec2(uv.x, 1.0 - uv.y)`
- [ ] Blend the texture color with a solid color using `mix()` in the fragment shader
- [ ] Tile the texture 3x3 by modifying the UV coordinates passed to the shader

---

### 1.5 — Transformations
> Source: https://learnopengl.com/Getting-started/Transformations

- [ ] Apply a model matrix (translation + rotation + scale) as a `uniform mat4`
- [ ] Rotate a textured quad over time using elapsed time
- [ ] Scale and translate the same quad independently

**Checkpoints:**
- [ ] Make the quad orbit around the center of the screen (sin/cos on position)
- [ ] Stack two transformations: rotate first, then translate — observe the difference vs translate first, then rotate
- [ ] Draw two quads with different model matrices using the same VAO and shader

---

### 1.6 — Coordinate systems + 3D
> Source: https://learnopengl.com/Getting-started/Coordinate-Systems

- [ ] Build a Model matrix, View matrix, and Projection matrix (MVP)
- [ ] Upload all three as uniforms
- [ ] Render a flat quad in 3D space (not screen space)

**Checkpoints:**
- [ ] Move the "camera" further back and observe the quad getting smaller (perspective)
- [ ] Rotate the model matrix and observe the quad rotating in 3D space
- [ ] Switch between perspective and orthographic projection and observe the difference

---

### 1.7 — First 3D object + depth
> Source: https://learnopengl.com/Getting-started/Coordinate-Systems (cube section)

- [ ] Define a cube's vertices and indices
- [ ] Enable depth testing (`GL.Enable(EnableCap.DepthTest)`)
- [ ] Render a rotating textured cube

**Checkpoints:**
- [ ] Disable depth testing and observe what breaks
- [ ] Draw 5 cubes at different positions using the same VAO, changing only the model matrix per draw call
- [ ] Make each cube rotate at a different speed based on its index

---

### 1.8 — Camera
> Source: https://learnopengl.com/Getting-started/Camera

- [ ] Build a view matrix from position + target (look-at)
- [ ] Move the camera with keyboard input (WASD)
- [ ] Rotate the camera with mouse input (yaw + pitch)

**Checkpoints:**
- [ ] Add a speed multiplier when holding Shift
- [ ] Clamp pitch so the camera cannot flip upside down
- [ ] Place the code into `FlyCameraSystem.cs` in `BitEngine.Sandbox/Systems/`

> ✋ After this checkpoint: the OpenGL learning phase is complete.
> Start migrating code to the correct engine projects (Epic 2+).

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

**Checkpoints:**
- [ ] Create 1000 entities with a `Transform` component and iterate all of them in a system — confirm no crash and no GC allocs per frame (use dotnet-counters or VS Diagnostic Tools)
- [ ] Add and remove a component from an entity mid-loop using deferred commands — confirm the store stays consistent
- [ ] Register two systems that both write to `Transform` — confirm execution order is deterministic by logging which runs first

---

## Epic 3 — Platform + OpenTK wiring
> `BitEngine.OpenTK`

- [ ] `OpenTkHost` wraps GameWindow, calls `EngineLoop.Tick` each frame
- [ ] `OpenTkHostOptions` (title, width, height, vsync)
- [ ] `OpenTkInput : IInput` (KeyboardState + MouseState)
- [ ] Move triangle/cube GL code from Epic 1 Sandbox → `OpenTkRenderer : IRenderer`
- [ ] `IRenderer` surface: `BeginFrame`, `EndFrame`, `DrawMesh`, `UploadMesh`, `UploadTexture`, `SetLight`

**Checkpoints:**
- [ ] Confirm that Sandbox has zero direct `GL.*` calls after the migration (all go through `IRenderer`)
- [ ] Swap `OpenTkRenderer` for a `NullRenderer` (empty implementation) and confirm the engine still boots without crashing
- [ ] Confirm input works: print key name to console on press, print mouse delta each frame

---

## Epic 4 — Asset loading
> `BitEngine.Runtime`

- [ ] `GltfModelLoader` loads `.gltf`/`.glb` → engine mesh data → `MeshHandle` via `IRenderer`
- [ ] `IAssetLoader`: `LoadMesh(path)`, `LoadTexture(path)`, `LoadSound(path)`
- [ ] Load + render a real glTF model in Sandbox
- [ ] Resources:
  - glTF spec: https://registry.khronos.org/glTF/specs/2.0/glTF-2.0.html
  - glTF2Loader (C#): https://github.com/KhronosGroup/glTF-CSharp-Loader
  - Free glTF models: https://sketchfab.com/features/gltf

**Checkpoints:**
- [ ] Load the [glTF sample model "DamagedHelmet"](https://github.com/KhronosGroup/glTF-Sample-Models/tree/main/2.0/DamagedHelmet) and render it in Sandbox
- [ ] Load a model with multiple submeshes and confirm all parts render correctly
- [ ] Load a model, render it, then unload it and confirm GPU resources are released (no memory leak across multiple loads)

---

## Epic 5 — Rendering systems
> `BitEngine.Core` systems + `BitEngine.OpenTK` renderer

- [ ] `RenderSystem : IRenderSystem` — queries `{Transform, RenderMesh}`, builds draw calls
- [ ] Camera system: `CameraMath.BuildView` + `BuildProjection`, upload as UBO/uniforms
- [ ] Basic lighting: `DirectionalLight` + `PointLight` structs, passed as uniforms
- [ ] Diffuse shading (Lambert) in GLSL fragment shader
- [ ] Optional: Blinn-Phong specular

**Checkpoints:**
- [ ] Render 100 entities with `{Transform, RenderMesh}` using the same mesh — confirm all 100 appear at their correct positions
- [ ] Move the directional light direction via keyboard input at runtime — confirm shading updates live
- [ ] Add a second camera entity and switch between them at runtime by toggling `Camera.Primary`

---

## Epic 6 — Audio
> `BitEngine.OpenTK`

- [ ] `OpenAlAudio : IAudio` (load WAV/OGG, Play, SetListener)
- [ ] 3D positional audio (OpenAL source position)
- [ ] `AudioSystem : ISystem` — syncs `AudioSource` component position with OpenAL
- [ ] Resources:
  - OpenTK OpenAL bindings: https://opentk.net/api/OpenTK.Audio.OpenAL.html
  - NVorbis (OGG): https://github.com/NVorbis/NVorbis

**Checkpoints:**
- [ ] Play a WAV sound when pressing a key
- [ ] Place an `AudioSource` entity at world position (10, 0, 0) and confirm the sound pans to the right as the listener faces it
- [ ] Loop a background music track and confirm it does not restart on each frame update

---

## Epic 7 — Input + camera controller
> Sandbox + Core

- [ ] `IInput`: `IsKeyDown(Key)`, `MouseDelta()`, `IsMouseButtonDown(MouseButton)`
- [ ] `OpenTkInput` implementation
- [ ] `FlyCameraSystem : ISystem` (WASD + mouse look, modifies `Transform` + `Camera` entity)

**Checkpoints:**
- [ ] Lock and hide the cursor when the game starts, release it on Escape
- [ ] Add Shift to sprint (2x speed) and confirm it feels responsive
- [ ] Confirm camera pitch is clamped and the camera cannot flip

---

## Epic 8 — Scene loading
> `BitEngine.Runtime`

- [ ] Define scene file format (JSON: entity list + component values)
- [ ] `SceneSerializer`: JSON file → `Scene` object
- [ ] `SceneLoader`: `Scene` → entities in `World` (with `SceneTag`)
- [ ] Load `main.scene` in Sandbox at startup
- [ ] Scene switch: `Unload(name)` + `Load(newScene)`

**Checkpoints:**
- [ ] Save the Sandbox scene to `main.scene`, delete all entities from code, reload from file — confirm the scene looks identical
- [ ] Switch from `main.scene` to `level2.scene` at runtime on keypress — confirm old entities are gone and new ones appear
- [ ] Corrupt the scene file intentionally and confirm the loader throws a clear, readable error (not a null reference)

---

## Epic 9 — Physics (designed to swap)
> `BitEngine.Core` (abstractions) + `BitEngine.Runtime` (starter impl)

- [ ] `IPhysicsWorld`: `Step(float dt)`, `AddBody`, `RemoveBody`, `GetBodyState`
- [ ] `IRigidBody`, `ICollider` interfaces
- [ ] `PhysicsSystem : IFixedSystem` — calls `IPhysicsWorld.Step`, writes back to `Transform`
- [ ] Starter: simple gravity + AABB (in `BitEngine.Runtime`)
- [ ] Later swap: BEPUphysics v2 adapter (separate project `BitEngine.Physics.Bepu`)
  - BEPUphysics v2: https://github.com/bepu/bepuphysics2

**Checkpoints:**
- [ ] Drop a box entity from height 10 and confirm it falls and stops at Y=0 (floor collision)
- [ ] Swap `SimplePhysicsWorld` for a `NullPhysicsWorld` (no-op) and confirm the engine still compiles and runs
- [ ] Confirm that physics runs at a fixed 60Hz tick regardless of rendering FPS by logging `fixedDt` — it must always be `0.01666...`

---

## Epic 10 — Open world / chunk streaming
> `BitEngine.Core` + `BitEngine.Runtime`

- [ ] `ChunkCoord` + `ChunkMath` (world position → chunk coord)
- [ ] `ChunkTag` component (marks which chunk an entity belongs to)
- [ ] `IChunkRepository`: `LoadChunkAsync`, `SaveChunkAsync`, `ChunkExists`
- [ ] `FileChunkRepository` (reads `.chunk` files from disk)
- [ ] `ChunkManager`: async load, sync entity creation, unload by radius
- [ ] Wire `ChunkManager.Update(playerPos)` + `ApplyPendingLoads()` in game loop

**Checkpoints:**
- [ ] Walk in a straight line and confirm chunks load ahead and unload behind (log to console)
- [ ] Set `LoadRadius = 1` and confirm only 9 chunks (3x3) are ever loaded simultaneously
- [ ] Modify an entity inside a loaded chunk, unload the chunk, reload it — confirm changes are saved and restored

---

## Epic 11 — First real scene
> Sandbox — brings everything together

- [ ] Load a glTF level model
- [ ] Free-fly camera (WASD + mouse look)
- [ ] At least one directional light and one point light
- [ ] At least one looping audio source placed in 3D space
- [ ] Basic AABB collision (player cannot walk through the floor)

**Checkpoints:**
- [ ] Record a short screen capture of the scene running at stable FPS and save it to `docs/demo.mp4`
- [ ] Profile one frame using VS Diagnostic Tools — identify the most expensive system call
- [ ] Confirm the engine boots, loads the scene, and reaches the game loop in under 2 seconds on your machine