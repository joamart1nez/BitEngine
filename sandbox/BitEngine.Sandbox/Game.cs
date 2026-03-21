using OpenTK.Graphics.ES30;
using OpenTK.Windowing.Common;
using OpenTK.Windowing.Desktop;
using OpenTK.Windowing.GraphicsLibraryFramework;

namespace BitEngine.Sandbox;

public class Game(int width, int height, string title) :
	GameWindow(GameWindowSettings.Default, new NativeWindowSettings() { ClientSize = new(width, height), Title = title })
{
	private readonly float[] _vertices = [
		 0.5f,  0.5f, 0.0f,  // top right
		 0.5f, -0.5f, 0.0f,  // bottom right
		-0.5f, -0.5f, 0.0f,  // bottom left
		-0.5f,  0.5f, 0.0f   // top left
	];

	private readonly uint[] _indices = [
		0, 1, 3,   // first triangle
		1, 2, 3    // second triangle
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

		int positionLocation = Shader.GetAttributeLocation("aPosition");

		GL.VertexAttribPointer(
			positionLocation, // Set the vertex attribute location to 0, which corresponds to the layout location in the vertex shader
			3, // Each vertex consists of 3 components (x, y, z)
			VertexAttribPointerType.Float, // The data type of each component is a float
			false, // Do not normalize the data
			3 * sizeof(float), // The stride (byte offset between consecutive vertices) is 3 * sizeof(float)
			0); // The offset of the first component is 0
		GL.EnableVertexAttribArray(positionLocation); // Enable the vertex attribute array at location 0
	}

	protected override void OnUnload()
	{
		base.OnUnload();

		GL.BindBuffer(BufferTarget.ArrayBuffer, 0);
		GL.DeleteBuffer(VBO);
	}

	protected override void OnUpdateFrame(FrameEventArgs e)
	{
		base.OnUpdateFrame(e);

		if (KeyboardState.IsKeyDown(Keys.Escape))
		{
			Close();
		}

		if (!KeyboardState.WasKeyDown(Keys.R) && KeyboardState.IsKeyDown(Keys.R))
		{
			float red = new Random().Next() / (float)int.MaxValue;
			float green = new Random().Next() / (float)int.MaxValue;
			float blue = new Random().Next() / (float)int.MaxValue;

			GL.ClearColor(red, green, blue, 1.0f);
		}
	}

	protected override void OnRenderFrame(FrameEventArgs e)
	{
		base.OnRenderFrame(e);
		GL.Clear(ClearBufferMask.ColorBufferBit);

		Shader!.Use();
		GL.DrawElements(
			PrimitiveType.Triangles, // Render the vertices as triangles
			_indices.Length, // Number of indices to be rendered
			DrawElementsType.UnsignedInt, // The type of the indices
			0); // The offset in the index buffer

		SwapBuffers();
	}

	protected override void OnFramebufferResize(FramebufferResizeEventArgs e)
	{
		base.OnFramebufferResize(e);
		GL.Viewport(0, 0, e.Width, e.Height);
	}
}
