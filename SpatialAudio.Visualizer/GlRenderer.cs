using Silk.NET.OpenGL;
using SpatialAudio.Telemetry;
using SpatialAudio.Visualizer.Core;
using System.Runtime.CompilerServices;

namespace SpatialAudio.Visualizer
{
    sealed class GlRenderer : IDisposable
    {
        GL _gl = null!;
        uint _program;
        int _uAspect;
        int _uInnerRadius;
        int _uBarSpan;
        int _uAngularWidth;
        int _uColorL;
        int _uColorR;
        uint _vao;
        uint _quadVbo;
        uint _instanceVbo;

        BarInstance[] _bars = new BarInstance[SceneBuilder.BarCount];
        public void Init(GL gl)
        {
            _gl = gl;
            _program = BuildProgram("bar.vert", "bar.frag");
            _uAspect = _gl.GetUniformLocation(_program, "uAspect");
            _uInnerRadius = _gl.GetUniformLocation(_program, "uInnerRadius");
            _uBarSpan = _gl.GetUniformLocation(_program, "uBarSpan");
            _uAngularWidth = _gl.GetUniformLocation(_program, "uAngularWidth");
            _uColorL = _gl.GetUniformLocation(_program, "uColorL");
            _uColorR = _gl.GetUniformLocation(_program, "uColorR");
            SetupGeometry();
        }

        private void SetupGeometry()
        {
            float[] vertices = {
                -0.5f, 0, 0.5f, 0, 0.5f, 1,
                -0.5f, 0, 0.5f, 1, -0.5f, 1};
            _vao = _gl.CreateVertexArray();
            _gl.BindVertexArray(_vao);
            _quadVbo = _gl.CreateBuffer();
            _gl.BindBuffer(BufferTargetARB.ArrayBuffer,_quadVbo);

            _gl.BufferData(BufferTargetARB.ArrayBuffer,
                (uint)(vertices.Length * sizeof(float)),
                new ReadOnlySpan<float>(vertices),
                BufferUsageARB.StaticDraw);

            _gl.VertexAttribPointer(
                0, 2, VertexAttribPointerType.Float,
                false, 8, IntPtr.Zero);
            _gl.EnableVertexAttribArray(0);

            _instanceVbo = _gl.CreateBuffer();
            _gl.BindBuffer(BufferTargetARB.ArrayBuffer, _instanceVbo);

            uint stride = (uint)Unsafe.SizeOf<BarInstance>();

            _gl.BufferData(BufferTargetARB.ArrayBuffer,
                (uint)(_bars.Length * Unsafe.SizeOf<BarInstance>()), new ReadOnlySpan<BarInstance>(_bars),BufferUsageARB.DynamicDraw);
            _gl.VertexAttribPointer(
                1, 1, VertexAttribPointerType.Float,
                false, stride, IntPtr.Zero);
            _gl.EnableVertexAttribArray(1);
            _gl.VertexAttribDivisor(1, 1);

            _gl.VertexAttribPointer(
                2, 1, VertexAttribPointerType.Float,
                false, stride, (IntPtr)(1 * sizeof(float)));
            _gl.EnableVertexAttribArray(2);
            _gl.VertexAttribDivisor(2, 1);

            _gl.VertexAttribPointer(
                3, 1, VertexAttribPointerType.Float,
                false, stride, (IntPtr)(2 * sizeof(float)));
            _gl.EnableVertexAttribArray(3);
            _gl.VertexAttribDivisor(3, 1);

            _gl.BindVertexArray(0);
            _gl.BindBuffer(BufferTargetARB.ArrayBuffer, 0);
        }

        public void Render(TelemetryFrame? frame, float aspect)
        {
        }

        //public void Render(float time)
        //{
        //    _gl.UseProgram(_program);
        //    float x = 0.45f * MathF.Cos(time);
        //    float y = 0.35f * MathF.Sin(time);
        //    _gl.Uniform2(_uOffset, x, y);
        //    float[] colors = new float[3];
        //    float phase = MathF.PI / 3;
        //    for(int i = 0; i < 3; i++)
        //    {
        //        colors[i] = 0.5f + 0.5f * MathF.Sin(time + phase * (i * 2));
        //    }
        //    _gl.Uniform4(_uColor, colors[0], colors[1],colors[2],1f);
        //    _gl.BindVertexArray(_vao);
        //    _gl.DrawArrays(PrimitiveType.Triangles, 0, 6);
        //    _gl.BindVertexArray(0);
        //}

        uint BuildProgram(string nameV, string nameF)
        {
            string vert = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Shaders", nameV));
            string frag = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Shaders", nameF));
            uint a = _gl.CreateShader(ShaderType.VertexShader);
            uint b = _gl.CreateShader(ShaderType.FragmentShader);

            _gl.ShaderSource(a, vert);
            _gl.CompileShader(a);
            _gl.ShaderSource(b, frag);
            _gl.CompileShader(b);

            _gl.GetShader(a, ShaderParameterName.CompileStatus, out int ok);
            if (ok == 0) throw new  InvalidOperationException($"Shader compile failed: \n{_gl.GetShaderInfoLog(a)}");
            _gl.GetShader(b, ShaderParameterName.CompileStatus, out ok);
            if (ok == 0) throw new InvalidOperationException($"Shader compile failed: \n{_gl.GetShaderInfoLog(b)}");

            uint program = _gl.CreateProgram();
            _gl.AttachShader(program, a);
            _gl.AttachShader(program, b);

            _gl.LinkProgram(program);
            _gl.GetProgram(program, ProgramPropertyARB.LinkStatus, out ok);
            if (ok == 0) throw new InvalidOperationException($"program link failed: \n{_gl.GetProgramInfoLog(program)}");

            _gl.DeleteShader(a);
            _gl.DeleteShader(b);
            return program;
        }

        public void Dispose()
        {
            _gl.DeleteProgram(_program);
            _gl.DeleteVertexArray(_vao);
        }
    }
}
