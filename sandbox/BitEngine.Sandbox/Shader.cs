using OpenTK.Graphics.ES30;

namespace BitEngine.Sandbox;

public class Shader : IDisposable
{
	public int Handle { get; private set; }

	private bool DisposedValue { get; set; } = false;


	public Shader(string vertexPath, string fragmentPath)
	{
		int vertexShader = CreateAndBindShader(vertexPath, ShaderType.VertexShader);
		int fragmentShader = CreateAndBindShader(fragmentPath, ShaderType.FragmentShader);

		CompileShader(vertexShader);
		CompileShader(fragmentShader);

		CreateProgram(vertexShader, fragmentShader);

		CleanUp(vertexShader, fragmentShader);
	}

	private static int CreateAndBindShader(string path, ShaderType type)
	{
		int shader = GL.CreateShader(type);
		string shaderSource = File.ReadAllText(path);
		GL.ShaderSource(shader, shaderSource);

		return shader;
	}

	private static void CompileShader(int shader)
	{
		GL.CompileShader(shader);
		GL.GetShader(shader, ShaderParameter.CompileStatus, out int success);

		if (success == 0)
		{
			string infoLog = GL.GetShaderInfoLog(shader);
			throw new InvalidDataException(infoLog);
		}
	}

	private void CreateProgram(int vertexShader, int fragmentShader)
	{
		Handle = GL.CreateProgram();

		GL.AttachShader(Handle, vertexShader);
		GL.AttachShader(Handle, fragmentShader);

		GL.LinkProgram(Handle);

		GL.GetProgram(Handle, GetProgramParameterName.LinkStatus, out int success);

		if (success == 0)
		{
			string infoLog = GL.GetProgramInfoLog(Handle);
			Console.WriteLine(infoLog);
		}
	}

	private void CleanUp(int vertexShader, int fragmentShader)
	{
		GL.DetachShader(Handle, vertexShader);
		GL.DetachShader(Handle, fragmentShader);
		GL.DeleteShader(fragmentShader);
		GL.DeleteShader(vertexShader);
	}

	public void Use()
	{
		GL.UseProgram(Handle);
	}

	public void SetInt(string name, int value)
	{
		int location = GL.GetUniformLocation(Handle, name);

		GL.Uniform1(location, value);
	}

	public int GetAttributeLocation(string name) => GL.GetAttribLocation(Handle, name);

	protected virtual void Dispose(bool disposing)
	{
		if (!DisposedValue)
		{
			GL.DeleteProgram(Handle);

			DisposedValue = true;
		}
	}

	~Shader()
	{
		if (DisposedValue == false)
		{
			Console.WriteLine("GPU Resource leak! Did you forget to call Dispose()?");
		}
	}


	public void Dispose()
	{
		Dispose(true);
		GC.SuppressFinalize(this);
	}
}
