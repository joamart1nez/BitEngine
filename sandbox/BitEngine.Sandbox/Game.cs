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
		-0.5f, -0.5f, 0.0f, //Bottom-left vertex
		 0.5f, -0.5f, 0.0f, //Bottom-right vertex
		 0.0f,  0.5f, 0.0f  //Top vertex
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

		Shader = new Shader(
			Path.Combine(AppContext.BaseDirectory, "assets/shaders/shader.vert"),
			Path.Combine(AppContext.BaseDirectory, "assets/shaders/shader.frag"));

		Shader.Use();

		SetRandomColorToUniform("ourColor");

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
			SetRandomColorToUniform("ourColor");
		}
	}

	private void SetRandomColorToUniform(string name)
	{
		float red = new Random().Next() / (float)int.MaxValue;
		float green = new Random().Next() / (float)int.MaxValue;
		float blue = new Random().Next() / (float)int.MaxValue;

		int vertexColorLocation = GL.GetUniformLocation(Shader!.Handle, name);
		GL.Uniform3(vertexColorLocation, red, green, blue);
	}

	protected override void OnRenderFrame(FrameEventArgs e)
	{
		base.OnRenderFrame(e);
		GL.Clear(ClearBufferMask.ColorBufferBit);

		Shader!.Use();

		GL.DrawArrays(
			PrimitiveType.Triangles, // Render the vertices as triangles
			0, // Starting index in the enabled arrays
			3); // Number of vertices to be rendered (in this case, 3 vertices for a single triangle)

		SwapBuffers();
	}

	protected override void OnFramebufferResize(FramebufferResizeEventArgs e)
	{
		base.OnFramebufferResize(e);
		GL.Viewport(0, 0, e.Width, e.Height);
	}
}
