# BitEngine — Simplified Project Structure

## Solution: `BitEngine.sln`

## Dependency rule (strict)
```
BitEngine.Core ← everything depends on this
BitEngine.Runtime ← depends on Core
BitEngine.OpenTK ← depends on Core + Runtime
BitEngine.Sandbox ← depends on everything
```
Core never references Runtime, OpenTK, or Sandbox.

---

## Projects

### `BitEngine.Core`
Contracts only. No OpenTK. No implementations.

```
BitEngine.Core/
├── ECS/
│   ├── Entity.cs               # readonly record struct Entity(int Id)
│   ├── World.cs                # entity + component storage + queries
│   ├── ISystem.cs              # void Update(World, float dt)
│   ├── IFixedSystem.cs         # void FixedUpdate(World, float dt)
│   ├── IRenderSystem.cs        # void Render(World)
│   └── SystemScheduler.cs      # runs systems in order
├── Components/
│   ├── Transform.cs            # Vector3 Position, Quaternion Rotation, Vector3 Scale
│   ├── Camera.cs               # FovRadians, Near, Far, bool Primary
│   ├── RenderMesh.cs           # MeshHandle, MaterialHandle
│   ├── RigidBody.cs            # Velocity, Mass
│   ├── Collider.cs             # Shape enum, Size
│   ├── AudioSource.cs          # SoundHandle, Volume, Loop
│   └── SceneTag.cs             # int SceneId (chunk/scene ownership)
├── Rendering/
│   ├── IRenderer.cs            # BeginFrame, EndFrame, DrawMesh, SetLight
│   ├── IAssetLoader.cs         # LoadMesh, LoadTexture, LoadSound
│   ├── Handles.cs              # MeshHandle, TextureHandle, MaterialHandle, SoundHandle
│   └── LightTypes.cs           # DirectionalLight, PointLight structs
├── Audio/
│   └── IAudio.cs               # LoadSound, Play, SetListener
├── Input/
│   └── IInput.cs               # IsKeyDown, MouseDelta, IsMouseButtonDown
├── Scene/
│   ├── IChunkRepository.cs     # LoadChunkAsync, SaveChunkAsync, ChunkExists
│   ├── SceneLoader.cs          # Load(Scene), Unload(sceneName)
│   ├── ChunkManager.cs         # Update(playerPos), ApplyPendingLoads
│   └── ChunkCoord.cs           # record struct + ChunkMath
└── EngineLoop.cs               # Tick(dt, fixedDt, fixedSteps): calls scheduler
```

---

### `BitEngine.Runtime`
Default engine implementations that ship with BitEngine.
No OpenTK here — pure C#.

```
BitEngine.Runtime/
├── ECS/
│   └── ComponentStore.cs       # sparse-set implementation
├── Assets/
│   └── GltfModelLoader.cs      # loads .gltf/.glb → MeshHandle via IRenderer
└── Scene/
    ├── SceneSerializer.cs      # JSON ↔ Scene file
    └── FileChunkRepository.cs  # IChunkRepository: reads .chunk files from disk
```

---

### `BitEngine.OpenTK`
All OpenTK-specific implementations.
References Core only (not Runtime directly where avoidable).

```
BitEngine.OpenTK/
├── Platform/
│   ├── OpenTkHost.cs           # GameWindow wrapper, owns the OS window + GL context
│   └── OpenTkHostOptions.cs    # Title, Width, Height, VSync
├── Rendering/
│   ├── OpenTkRenderer.cs       # IRenderer implementation (VAO/VBO/shaders/textures)
│   ├── GlMesh.cs               # internal GPU mesh resource
│   ├── GlTexture.cs            # internal GPU texture resource
│   └── GlShader.cs             # compile/link GLSL shaders
├── Audio/
│   └── OpenAlAudio.cs          # IAudio implementation via OpenAL (OpenTK bindings)
└── Input/
    └── OpenTkInput.cs          # IInput implementation via OpenTK KeyboardState/MouseState
```

---

### `BitEngine.Sandbox`
Your test game. Entry point lives here.

```
BitEngine.Sandbox/
├── Program.cs                  # composition root, wires everything, starts loop
├── Systems/
│   ├── FlyCameraSystem.cs      # ISystem: WASD + mouse look
│   └── RotationSystem.cs       # ISystem: spins objects (debug/demo)
├── Scenes/
│   └── main.scene              # JSON scene file
└── assets/
    ├── models/
    ├── textures/
    ├── shaders/
    └── audio/
```