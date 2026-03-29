using OpenTK.Graphics.ES30;
using OpenTK.Windowing.Common;
using OpenTK.Windowing.Desktop;
using OpenTK.Windowing.GraphicsLibraryFramework;

namespace BitEngine.Sandbox;

public class Game(int width, int height, string title) :
	GameWindow(GameWindowSettings.Default, new NativeWindowSettings() { ClientSize = new(width, height), Title = title })
{
	private readonly float[] _vertices =
	[
		//Position          Texture coordinates
		 0.5f,  0.5f, 0.0f, 1.0f, 1.0f, // top right
		 0.5f, -0.5f, 0.0f, 1.0f, 0.0f, // bottom right
		-0.5f, -0.5f, 0.0f, 0.0f, 0.0f, // bottom left
		-0.5f,  0.5f, 0.0f, 0.0f, 1.0f  // top left
	];

	private readonly uint[] _indices =
	[
		0, 1, 3, // first triangle
		1, 2, 3  // second triangle
	];

	/// <summary>
	/// Represents the Vertex Buffer Object (VBO) that will be used to store vertex data on the GPU. 
	/// It is generated and bound in the OnLoad method, and deleted in the OnUnload method to free up resources.
	/// </summary>
	private int VBO { get; set; }

	/// <summary>
	/// Contains information about the vertex data layout and how it should be interpreted by the GPU. 
	/// In a complete implementation, it would be configured to specify how vertex attributes are laid out in the vertex buffer.
	/// </summary>
	private int VAO { get; set; }

	/// <summary>
	/// Represents the Element Buffer Object (EBO) that will be used to store index data on the GPU.
	/// </summary>
	private int EBO { get; set; }

	private Shader? Shader { get; set; }

	private Texture? Texture1 { get; set; }
	private Texture? Texture2 { get; set; }

	protected override void OnLoad()
	{
		base.OnLoad();
		GL.ClearColor(0.1f, 0.2f, 0.3f, 1.0f);

		VAO = GL.GenVertexArray();
		GL.BindVertexArray(VAO);

		VBO = GL.GenBuffer();
		GL.BindBuffer(BufferTarget.ArrayBuffer, VBO);
		GL.BufferData(BufferTarget.ArrayBuffer, _vertices.Length * sizeof(float), _vertices, BufferUsageHint.StaticDraw);

		EBO = GL.GenBuffer();
		GL.BindBuffer(BufferTarget.ElementArrayBuffer, EBO);
		GL.BufferData(BufferTarget.ElementArrayBuffer, _indices.Length * sizeof(uint), _indices, BufferUsageHint.StaticDraw);

		Shader = new Shader(
			Path.Combine(AppContext.BaseDirectory, "assets/shaders/shader.vert"),
			Path.Combine(AppContext.BaseDirectory, "assets/shaders/shader.frag"));

		Shader.Use();

		Shader.SetInt("texture1", 0);
		Shader.SetInt("texture2", 1);

		int positionLocation = Shader.GetAttributeLocation("aPosition");
		int texCoordLocation = Shader.GetAttributeLocation("aTexCoord");

		if (positionLocation == -1)
		{
			Console.WriteLine("Warning: 'aPosition' attribute not found in shader.");
		}

		if (texCoordLocation == -1)
		{
			Console.WriteLine("Warning: 'aTexCoord' attribute not found in shader.");
		}

		GL.VertexAttribPointer(positionLocation, 3, VertexAttribPointerType.Float, false, 5 * sizeof(float), 0);
		GL.EnableVertexAttribArray(positionLocation);

		GL.EnableVertexAttribArray(texCoordLocation);
		GL.VertexAttribPointer(texCoordLocation, 2, VertexAttribPointerType.Float, false, 5 * sizeof(float), 3 * sizeof(float));

		Texture1 = new Texture(Path.Combine(AppContext.BaseDirectory, "assets/textures/container.jpg"), TextureUnit.Texture0);
		Texture2 = new Texture(Path.Combine(AppContext.BaseDirectory, "assets/textures/awesomeface.png"), TextureUnit.Texture1);

		Texture1.Use(TextureUnit.Texture0);
		Texture2.Use(TextureUnit.Texture1);
	}

	protected override void OnUnload()
	{
		base.OnUnload();

		GL.BindBuffer(BufferTarget.ArrayBuffer, 0);
		GL.BindBuffer(BufferTarget.ElementArrayBuffer, 0);
		GL.DeleteBuffer(VBO);
		GL.DeleteBuffer(EBO);
	}

	protected override void OnUpdateFrame(FrameEventArgs e)
	{
		base.OnUpdateFrame(e);

		if (KeyboardState.IsKeyDown(Keys.Escape))
		{
			Close();
		}
	}

	protected override void OnRenderFrame(FrameEventArgs e)
	{
		base.OnRenderFrame(e);
		GL.Clear(ClearBufferMask.ColorBufferBit);

		Texture1!.Use(TextureUnit.Texture0);
		Texture2!.Use(TextureUnit.Texture1);
		Shader!.Use();

		GL.DrawElements(PrimitiveType.Triangles, _indices.Length, DrawElementsType.UnsignedInt, 0);

		SwapBuffers();
	}

	protected override void OnFramebufferResize(FramebufferResizeEventArgs e)
	{
		base.OnFramebufferResize(e);
		GL.Viewport(0, 0, e.Width, e.Height);
	}
}
