// Draws the orb with Direct3D 11: into a composition drawing surface for the live orb, or
// into a texture read back as pixels for the still marks, the tour and the tests. One device per process; a hardware one, or WARP (Windows'
// software rasterizer) when there is no usable GPU, as on the build VM. If neither can be made, or the shader doesn't compile, `Shared` is null
// and every orb draws its flat stand-in (`SamOrb`): the orb never takes the app down.
using System.Diagnostics;
using System.Numerics;
using System.Runtime.InteropServices;
using System.Text;
using OpenGrind.Session;
using TerraFX.Interop.DirectX;
using TerraFX.Interop.Windows;
using static TerraFX.Interop.DirectX.D3D11;
using static TerraFX.Interop.DirectX.DirectX;
using static TerraFX.Interop.Windows.Windows;
#if !OG_PURE
using Microsoft.Graphics.DirectX;
using Microsoft.UI.Composition;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Hosting;
using Microsoft.UI.Xaml.Media;
#endif

namespace OpenGrind.App;

/// One frame as a premultiplied BGRA picture in sRGB, top row first.
public sealed record OrbPicture(byte[] Bgra, int Width, int Height)
{
    public byte Alpha(int x, int y) => Bgra[(y * Width + x) * 4 + 3];
    public byte Red(int x, int y) => Bgra[(y * Width + x) * 4 + 2];
    public byte Blue(int x, int y) => Bgra[(y * Width + x) * 4];
}

public sealed unsafe class SamOrbRenderer
{
    /// Null when there is no Direct3D device or the shader didn't compile; the orb then draws a plain gradient disc.
    public static SamOrbRenderer? Shared => shared.Value;
    private static readonly Lazy<SamOrbRenderer?> shared = new(() =>
    {
        try
        {
            return new SamOrbRenderer();
        }
        catch (Exception e)
        {
            Log.Error($"The orb's shader couldn't be set up: {e.Message}");
            return null;
        }
    });

    /// Everything that touches the device's immediate context (it isn't thread safe) takes this: the render thread, a resize, a picture.
    public readonly object Gate = new();
    /// Whether the device is WARP, the software one.
    public bool IsSoftware { get; private set; }
    /// How long compiling the shader took, seconds.
    public double CompileSeconds { get; }
    public static readonly DXGI_FORMAT PixelFormat = DXGI_FORMAT.DXGI_FORMAT_B8G8R8A8_UNORM;

    private ID3D11Device* device;
    private ID3D11DeviceContext* context;
    private ID3D11VertexShader* vertexShader;
    private ID3D11PixelShader* pixelShader;
    private ID3D11Buffer* constants;
    private ID3D11BlendState* blend;
    private ID3D11RasterizerState* rasterizer;
    private IDXGIOutput* output;

    private SamOrbRenderer()
    {
        // OPENGRIND_ORB_DEVICE=none or warp: dev switches to try the fallbacks on a machine that has a GPU.
        var forced = Environment.GetEnvironmentVariable("OPENGRIND_ORB_DEVICE");
        if (forced == "none") throw new InvalidOperationException("no device (forced)");
        var levels = stackalloc D3D_FEATURE_LEVEL[] { D3D_FEATURE_LEVEL.D3D_FEATURE_LEVEL_11_0, D3D_FEATURE_LEVEL.D3D_FEATURE_LEVEL_10_1, D3D_FEATURE_LEVEL.D3D_FEATURE_LEVEL_10_0 };
        var flags = (uint)D3D11_CREATE_DEVICE_FLAG.D3D11_CREATE_DEVICE_BGRA_SUPPORT;
        HRESULT made = default;
        fixed (ID3D11Device** pDevice = &device)
        fixed (ID3D11DeviceContext** pContext = &context)
        {
            if (forced != "warp")
            {
                made = D3D11CreateDevice(null, D3D_DRIVER_TYPE.D3D_DRIVER_TYPE_HARDWARE, HMODULE.NULL, flags, levels, 3, D3D11_SDK_VERSION, pDevice, null, pContext);
            }
            if (made.FAILED || forced == "warp")
            {
                made = D3D11CreateDevice(null, D3D_DRIVER_TYPE.D3D_DRIVER_TYPE_WARP, HMODULE.NULL, flags, levels, 3, D3D11_SDK_VERSION, pDevice, null, pContext);
                IsSoftware = true;
            }
        }
        Check(made, "D3D11CreateDevice");
        var start = Stopwatch.GetTimestamp();
        try
        {
            vertexShader = MakeVertexShader();
            pixelShader = MakePixelShader();
            MakeState();
            FindOutput();
            // The compositor copies out of its surfaces with this device too, on its own threads.
            ID3D11Multithread* multithread;
            if (device->QueryInterface(__uuidof<ID3D11Multithread>(), (void**)&multithread).SUCCEEDED)
            {
                multithread->SetMultithreadProtected(true);
                multithread->Release();
            }
        }
        catch
        {
            Release();
            throw;
        }
        CompileSeconds = Stopwatch.GetElapsedTime(start).TotalSeconds;
        Log.Notice($"The orb draws with {(IsSoftware ? "the software rasterizer (WARP)" : "the GPU")}; its shader took {CompileSeconds * 1000:0} ms to set up");
    }

    private void Release()
    {
        if (constants != null) constants->Release();
        if (blend != null) blend->Release();
        if (rasterizer != null) rasterizer->Release();
        if (pixelShader != null) pixelShader->Release();
        if (vertexShader != null) vertexShader->Release();
        if (output != null) output->Release();
        if (context != null) context->Release();
        if (device != null) device->Release();
        constants = null; blend = null; rasterizer = null; pixelShader = null; vertexShader = null; output = null; context = null; device = null;
    }

    private static void Check(HRESULT result, string what)
    {
        if (result.FAILED) throw new InvalidOperationException($"{what} failed (0x{result.Value:X8})");
    }

    private static byte[] Compile(string entry, string target)
    {
        var source = Encoding.UTF8.GetBytes(SamOrbShader.Source);
        ID3DBlob* code = null;
        ID3DBlob* errors = null;
        HRESULT result;
        fixed (byte* src = source)
        fixed (byte* name = Encoding.ASCII.GetBytes(entry + "\0"))
        fixed (byte* profile = Encoding.ASCII.GetBytes(target + "\0"))
        {
            // Optimization level 3, as Metal's fast math: the noise is the cost of the frame.
            result = D3DCompile(src, (nuint)source.Length, null, null, null, (sbyte*)name, (sbyte*)profile, 1u << 15, 0, &code, &errors);
        }
        try
        {
            if (result.FAILED)
            {
                var message = errors == null ? "" : Marshal.PtrToStringAnsi((IntPtr)errors->GetBufferPointer(), (int)errors->GetBufferSize());
                throw new InvalidOperationException($"The orb's shader didn't compile ({entry}): {message}");
            }
            var bytes = new byte[(int)code->GetBufferSize()];
            Marshal.Copy((IntPtr)code->GetBufferPointer(), bytes, 0, bytes.Length);
            return bytes;
        }
        finally
        {
            if (code != null) code->Release();
            if (errors != null) errors->Release();
        }
    }

    private ID3D11VertexShader* MakeVertexShader()
    {
        var bytes = Compile(SamOrbShader.VertexEntry, "vs_4_0");
        ID3D11VertexShader* shader;
        fixed (byte* code = bytes) Check(device->CreateVertexShader(code, (nuint)bytes.Length, null, &shader), "CreateVertexShader");
        return shader;
    }

    private ID3D11PixelShader* MakePixelShader()
    {
        var bytes = Compile(SamOrbShader.FragmentEntry, "ps_4_0");
        ID3D11PixelShader* shader;
        fixed (byte* code = bytes) Check(device->CreatePixelShader(code, (nuint)bytes.Length, null, &shader), "CreatePixelShader");
        return shader;
    }

    private void MakeState()
    {
        var buffer = new D3D11_BUFFER_DESC { ByteWidth = ConstantFloats * sizeof(float), Usage = D3D11_USAGE.D3D11_USAGE_DEFAULT, BindFlags = (uint)D3D11_BIND_FLAG.D3D11_BIND_CONSTANT_BUFFER };
        ID3D11Buffer* made;
        Check(device->CreateBuffer(&buffer, null, &made), "CreateBuffer");
        constants = made;
        // Premultiplied alpha over whatever is already there (a clear canvas, or a picture's background).
        var blendDesc = default(D3D11_BLEND_DESC);
        blendDesc.RenderTarget[0] = new D3D11_RENDER_TARGET_BLEND_DESC
        {
            BlendEnable = true,
            SrcBlend = D3D11_BLEND.D3D11_BLEND_ONE, DestBlend = D3D11_BLEND.D3D11_BLEND_INV_SRC_ALPHA, BlendOp = D3D11_BLEND_OP.D3D11_BLEND_OP_ADD,
            SrcBlendAlpha = D3D11_BLEND.D3D11_BLEND_ONE, DestBlendAlpha = D3D11_BLEND.D3D11_BLEND_INV_SRC_ALPHA, BlendOpAlpha = D3D11_BLEND_OP.D3D11_BLEND_OP_ADD,
            RenderTargetWriteMask = (byte)D3D11_COLOR_WRITE_ENABLE.D3D11_COLOR_WRITE_ENABLE_ALL,
        };
        ID3D11BlendState* madeBlend;
        Check(device->CreateBlendState(&blendDesc, &madeBlend), "CreateBlendState");
        blend = madeBlend;
        // The shader's triangle runs the other way round to Direct3D's front face, and Metal draws both: no culling.
        var raster = new D3D11_RASTERIZER_DESC { FillMode = D3D11_FILL_MODE.D3D11_FILL_SOLID, CullMode = D3D11_CULL_MODE.D3D11_CULL_NONE, DepthClipEnable = true };
        ID3D11RasterizerState* madeRaster;
        Check(device->CreateRasterizerState(&raster, &madeRaster), "CreateRasterizerState");
        rasterizer = madeRaster;
    }

    private void FindOutput()
    {
        IDXGIDevice* dxgi;
        Check(device->QueryInterface(__uuidof<IDXGIDevice>(), (void**)&dxgi), "IDXGIDevice");
        IDXGIAdapter* adapter;
        var got = dxgi->GetAdapter(&adapter);
        dxgi->Release();
        Check(got, "GetAdapter");
        // The display's vertical blank paces the live orbs; WARP has no output, and the pacing then falls back to a timer.
        IDXGIOutput* first;
        if (adapter->EnumOutputs(0, &first).SUCCEEDED) output = first;
        adapter->Release();
    }

    /// The uniforms' floats: a float2, sixteen floats, padding to the next 16 bytes, five float4 (see `SamOrbShader.Source`).
    private const int ConstantFloats = 40;

    private void Encode(OrbUniforms uniforms, ID3D11RenderTargetView* target, int width, int height, Vector4 clear)
    {
        var f = stackalloc float[ConstantFloats];
        f[0] = width; f[1] = height;
        f[2] = uniforms.Radius; f[3] = uniforms.Scale; f[4] = uniforms.Flow; f[5] = uniforms.Wobble; f[6] = uniforms.Deform; f[7] = uniforms.Glow;
        f[8] = uniforms.Hue; f[9] = uniforms.Gather; f[10] = uniforms.Swirl; f[11] = uniforms.Ripple; f[12] = uniforms.RipplePhase;
        f[13] = uniforms.Brightness; f[14] = uniforms.Dark; f[15] = uniforms.Aura; f[16] = uniforms.Level; f[17] = uniforms.Pulse;
        f[18] = 0; f[19] = 0;
        Vector4[] colors = [uniforms.Deep, uniforms.Body, uniforms.Middle, uniforms.Highlight, uniforms.Ice];
        for (var i = 0; i < 5; i++)
        {
            f[20 + i * 4] = colors[i].X; f[21 + i * 4] = colors[i].Y; f[22 + i * 4] = colors[i].Z; f[23 + i * 4] = colors[i].W;
        }
        context->UpdateSubresource((ID3D11Resource*)constants, 0, null, f, 0, 0);
        var color = stackalloc float[4] { clear.X, clear.Y, clear.Z, clear.W };
        context->ClearRenderTargetView(target, color);
        var targets = stackalloc ID3D11RenderTargetView*[1] { target };
        context->OMSetRenderTargets(1, targets, null);
        var viewport = new D3D11_VIEWPORT { TopLeftX = 0, TopLeftY = 0, Width = width, Height = height, MinDepth = 0, MaxDepth = 1 };
        context->RSSetViewports(1, &viewport);
        context->RSSetState(rasterizer);
        context->OMSetBlendState(blend, null, 0xFFFFFFFF);
        context->IASetInputLayout(null);
        context->IASetPrimitiveTopology(D3D_PRIMITIVE_TOPOLOGY.D3D_PRIMITIVE_TOPOLOGY_TRIANGLELIST);
        context->VSSetShader(vertexShader, null, 0);
        context->PSSetShader(pixelShader, null, 0);
        var buffers = stackalloc ID3D11Buffer*[1] { constants };
        context->PSSetConstantBuffers(0, 1, buffers);
        context->Draw(3, 0);
    }

    /// One frame as a picture. `background` (sRGB, opaque) fills the canvas first; null leaves it clear.
    public OrbPicture? Image(OrbUniforms uniforms, int width, int height, Vector3? background = null)
    {
        if (width <= 0 || height <= 0) return null;
        lock (Gate)
        {
            ID3D11Texture2D* target = null;
            ID3D11Texture2D* staging = null;
            ID3D11RenderTargetView* view = null;
            try
            {
                var desc = new D3D11_TEXTURE2D_DESC
                {
                    Width = (uint)width, Height = (uint)height, MipLevels = 1, ArraySize = 1, Format = PixelFormat,
                    SampleDesc = new DXGI_SAMPLE_DESC { Count = 1, Quality = 0 },
                    Usage = D3D11_USAGE.D3D11_USAGE_DEFAULT, BindFlags = (uint)D3D11_BIND_FLAG.D3D11_BIND_RENDER_TARGET,
                };
                if (device->CreateTexture2D(&desc, null, &target).FAILED) return null;
                if (device->CreateRenderTargetView((ID3D11Resource*)target, null, &view).FAILED) return null;
                desc.Usage = D3D11_USAGE.D3D11_USAGE_STAGING;
                desc.BindFlags = 0;
                desc.CPUAccessFlags = (uint)D3D11_CPU_ACCESS_FLAG.D3D11_CPU_ACCESS_READ;
                if (device->CreateTexture2D(&desc, null, &staging).FAILED) return null;
                var clear = background is { } b ? new Vector4(b.X, b.Y, b.Z, 1) : Vector4.Zero;
                var sized = uniforms with { Resolution = new Vector2(width, height) };
                Encode(sized, view, width, height, clear);
                context->CopyResource((ID3D11Resource*)staging, (ID3D11Resource*)target);
                D3D11_MAPPED_SUBRESOURCE mapped;
                if (context->Map((ID3D11Resource*)staging, 0, D3D11_MAP.D3D11_MAP_READ, 0, &mapped).FAILED) return null;
                var bytes = new byte[width * height * 4];
                for (var y = 0; y < height; y++)
                {
                    Marshal.Copy((IntPtr)((byte*)mapped.pData + (long)y * mapped.RowPitch), bytes, y * width * 4, width * 4);
                }
                context->Unmap((ID3D11Resource*)staging, 0);
                return new OrbPicture(bytes, width, height);
            }
            finally
            {
                if (view != null) view->Release();
                if (staging != null) staging->Release();
                if (target != null) target->Release();
            }
        }
    }

    // The live orbs' side: a composition drawing surface, which the compositor draws as it draws XAML's own content, alpha and all. (A
    // composition swap chain, what a `SwapChainPanel` shows, came out as an opaque black square round the sphere on a Windows 11 laptop,
    // with WARP as with its GPUs.) The caller holds `Gate`.

    /// The device, for the compositor's graphics device (`ICompositorInterop::CreateGraphicsDevice`).
    internal IntPtr Device => (IntPtr)device;

    /// The texture a live orb draws into before it is copied into its surface, with its render target view. False if it can't be made.
    internal bool MakeCanvas(int width, int height, out ID3D11Texture2D* canvas, out ID3D11RenderTargetView* view)
    {
        canvas = null;
        view = null;
        var desc = new D3D11_TEXTURE2D_DESC
        {
            Width = (uint)width, Height = (uint)height, MipLevels = 1, ArraySize = 1, Format = PixelFormat,
            SampleDesc = new DXGI_SAMPLE_DESC { Count = 1, Quality = 0 },
            Usage = D3D11_USAGE.D3D11_USAGE_DEFAULT, BindFlags = (uint)D3D11_BIND_FLAG.D3D11_BIND_RENDER_TARGET,
        };
        ID3D11Texture2D* made;
        if (device->CreateTexture2D(&desc, null, &made).FAILED) return false;
        ID3D11RenderTargetView* madeView;
        if (device->CreateRenderTargetView((ID3D11Resource*)made, null, &madeView).FAILED)
        {
            made->Release();
            return false;
        }
        canvas = made;
        view = madeView;
        return true;
    }

    /// Draws `uniforms` into `canvas` and copies that into the drawing surface (its `ICompositionDrawingSurfaceInterop`), which the
    /// compositor shows on its next frame. False if the device or the surface was lost.
    internal bool Draw(OrbUniforms uniforms, ID3D11Texture2D* canvas, ID3D11RenderTargetView* view, IntPtr surface, int width, int height)
    {
        var sized = uniforms with { Resolution = new Vector2(width, height) };
        Encode(sized, view, width, height, Vector4.Zero);
        // BeginDraw (slot 3) hands out the texture the surface lives in, and where in it; EndDraw (slot 4) gives it back.
        var vtable = *(IntPtr**)surface;
        var beginDraw = (delegate* unmanaged[Stdcall]<IntPtr, RECT*, Guid*, void**, POINT*, int>)vtable[3];
        var endDraw = (delegate* unmanaged[Stdcall]<IntPtr, int>)vtable[4];
        var iid = *(Guid*)__uuidof<ID3D11Texture2D>();
        ID3D11Texture2D* target;
        POINT offset;
        if (beginDraw(surface, null, &iid, (void**)&target, &offset) < 0) return false;
        context->CopySubresourceRegion((ID3D11Resource*)target, 0, (uint)offset.x, (uint)offset.y, 0, (ID3D11Resource*)canvas, 0, null);
        target->Release();
        return endDraw(surface) >= 0;
    }

    /// Blocks until the display's next vertical blank; false if there is no display output to wait on.
    internal bool WaitForVBlank() => output != null && output->WaitForVBlank().SUCCEEDED;
}

#if !OG_PURE
/// The thread every live orb draws on. One loop for all the orbs, paced by the display's vertical blank (or a timer where there is none), so
/// drawing never waits on the UI thread (layout, the editor's web view) and never adds to it. With nothing visible and moving it sleeps on a
/// monitor and costs no CPU.
public static class SamOrbRenderThread
{
    private static readonly object gate = new();
    private static readonly List<SamOrbRenderLoop> loops = [];
    private static Thread? thread;

    internal static void Add(SamOrbRenderLoop loop)
    {
        lock (gate)
        {
            if (!loops.Contains(loop)) loops.Add(loop);
            if (thread is null)
            {
                thread = new Thread(Run) { Name = "OpenGrind.Orb", IsBackground = true, Priority = ThreadPriority.AboveNormal };
                thread.Start();
            }
            Monitor.PulseAll(gate);
        }
    }

    internal static void Remove(SamOrbRenderLoop loop)
    {
        lock (gate) loops.Remove(loop);
    }

    /// Something changed: a loop may have work (an input, a window shown).
    internal static void Wake()
    {
        lock (gate) Monitor.PulseAll(gate);
    }

    private static void Run()
    {
        var clock = Stopwatch.StartNew();
        var active = new List<SamOrbRenderLoop>();
        var vblank = true;
        var quick = 0;
        var next = 0.0;
        while (true)
        {
            lock (gate)
            {
                while (true)
                {
                    active.Clear();
                    foreach (var loop in loops) if (loop.IsActive) active.Add(loop);
                    if (active.Count > 0) break;
                    Monitor.Wait(gate);
                }
            }
            // The frame clock: the display's vertical blank; if that doesn't work (no output, or it returns at once), 60 Hz by the timer.
            var renderer = active[0].Renderer;
            var before = clock.Elapsed.TotalSeconds;
            if (vblank)
            {
                if (!renderer.WaitForVBlank()) vblank = false;
                else if (clock.Elapsed.TotalSeconds - before < 0.002 && ++quick >= 5) vblank = false;
                else if (clock.Elapsed.TotalSeconds - before >= 0.002) quick = 0;
            }
            if (!vblank)
            {
                next = Math.Max(next + 1.0 / 60, before);
                var wait = next - clock.Elapsed.TotalSeconds;
                if (wait > 0.0005) Thread.Sleep(TimeSpan.FromSeconds(wait));
                else if (wait < -0.1) next = clock.Elapsed.TotalSeconds;
            }
            var now = clock.Elapsed.TotalSeconds;
            foreach (var loop in active)
            {
                try
                {
                    loop.Tick(now);
                }
                catch (Exception e)
                {
                    Log.Error($"An orb couldn't be drawn: {e.Message}");
                    loop.Fail();
                }
            }
        }
    }
}

/// One live orb's drawing: its surface, motion and inputs. Everything here but `Update`, `SetVisible`, `StillUniforms` and the surface's
/// attach, resize and release (the UI thread's, under the renderer's `Gate`) runs on `SamOrbRenderThread`.
public sealed unsafe class SamOrbRenderLoop
{
    private sealed class SharedState
    {
        public OrbInputs Inputs = new();
        public VoiceLevelMeter? Voice;
        public bool Visible;
        public bool Paused = true;
        public OrbUniforms? Last;
        public long LastDrawn;
    }

    public SamOrbRenderer Renderer { get; }
    /// Raised (on the render thread) once drawing can't go on: a lost device, a surface that won't take a frame.
    public event Action? Failed;
    private readonly object sync = new();
    private readonly SharedState shared = new();
    // The drawing surface's `ICompositionDrawingSurfaceInterop` and the texture drawn before it is copied in, under `Renderer.Gate`.
    private IntPtr surface;
    private ID3D11Texture2D* canvas;
    private ID3D11RenderTargetView* target;
    private int width, height;
    // Render thread only.
    private OrbMotion? motion;
    private double lastTimestamp = double.NaN;
    private double lastFrame = double.NegativeInfinity;
    private bool full = true;
    private FrameStats stats = new();
    private bool failed;

    public SamOrbRenderLoop(SamOrbRenderer renderer)
    {
        Renderer = renderer;
    }

    /// Whether the render thread has anything to do for this orb.
    internal bool IsActive
    {
        get
        {
            lock (sync) return shared.Visible && !shared.Paused && surface != IntPtr.Zero && !failed;
        }
    }

    /// New inputs from the control. Wakes a loop paused because it had settled.
    public void Update(OrbInputs inputs, VoiceLevelMeter? voice)
    {
        bool changed;
        lock (sync)
        {
            changed = shared.Inputs != inputs || !ReferenceEquals(shared.Voice, voice);
            shared.Inputs = inputs;
            shared.Voice = voice;
            if (changed) shared.Paused = false;
        }
        if (changed) SamOrbRenderThread.Wake();
    }

    /// On screen in a visible window, or not.
    public void SetVisible(bool visible)
    {
        lock (sync)
        {
            shared.Visible = visible;
            if (visible) shared.Paused = false;
            if (!visible) lastTimestamp = double.NaN;
        }
        SamOrbRenderThread.Wake();
    }

    /// The frame on screen now, or the settled look for the current inputs if nothing has been drawn lately (a hidden window): what the tour
    /// draws in the orb's place. `settled` always gives the settled look: the tour's pictures hold every orb at the same phase, so a Mac
    /// picture and a Windows one can lie side by side (the Mac's window isn't drawing when it takes them; a Windows one always is).
    public OrbUniforms StillUniforms(bool settled = false)
    {
        lock (sync)
        {
            if (!settled && shared.Last is { } last && Stopwatch.GetElapsedTime(shared.LastDrawn).TotalSeconds < 0.5) return last;
            return OrbMotion.Still(shared.Inputs);
        }
    }

    /// Draws into `drawingSurface` (an `ICompositionDrawingSurfaceInterop`, which this keeps a reference to) at `pixelWidth` × `pixelHeight`.
    /// False if its canvas can't be made.
    internal bool Attach(IntPtr drawingSurface, int pixelWidth, int pixelHeight)
    {
        lock (Renderer.Gate)
        {
            ReleaseSurface();
            if (!Renderer.MakeCanvas(pixelWidth, pixelHeight, out var madeCanvas, out var view)) return false;
            Marshal.AddRef(drawingSurface);
            surface = drawingSurface;
            canvas = madeCanvas;
            target = view;
            width = pixelWidth;
            height = pixelHeight;
            lock (sync) shared.Paused = false;
        }
        SamOrbRenderThread.Wake();
        return true;
    }

    /// The view's size in pixels changed: the surface and the canvas follow it.
    internal bool Resize(int pixelWidth, int pixelHeight)
    {
        lock (Renderer.Gate)
        {
            if (surface == IntPtr.Zero) return false;
            if (pixelWidth == width && pixelHeight == height) return true;
            var resize = (delegate* unmanaged[Stdcall]<IntPtr, SIZE, int>)(*(IntPtr**)surface)[5];
            if (resize(surface, new SIZE { cx = pixelWidth, cy = pixelHeight }) < 0) return false;
            ReleaseCanvas();
            if (!Renderer.MakeCanvas(pixelWidth, pixelHeight, out var madeCanvas, out var view)) return false;
            canvas = madeCanvas;
            target = view;
            width = pixelWidth;
            height = pixelHeight;
            lock (sync) shared.Paused = false;
        }
        SamOrbRenderThread.Wake();
        return true;
    }

    private void ReleaseCanvas()
    {
        if (target != null) target->Release();
        if (canvas != null) canvas->Release();
        target = null;
        canvas = null;
    }

    internal void ReleaseSurface()
    {
        lock (Renderer.Gate)
        {
            ReleaseCanvas();
            if (surface != IntPtr.Zero) Marshal.Release(surface);
            surface = IntPtr.Zero;
        }
    }

    internal void Fail()
    {
        if (failed) return;
        failed = true;
        Failed?.Invoke();
    }

    /// One frame, if this orb is due one: every tick while something moves quickly, 30 Hz while it only breathes.
    internal void Tick(double now)
    {
        OrbInputs inputs;
        VoiceLevelMeter? voice;
        lock (sync)
        {
            if (!shared.Visible || shared.Paused) return;
            inputs = shared.Inputs;
            voice = shared.Voice;
        }
        if (FrameStats.ForcedMood is { } forced) inputs = inputs with { Mood = forced };
        // A frame every vertical blank at full rate; at 30 Hz, one in two (a little early is fine: the display is 60, 90, 120 or more).
        if (now - lastFrame < (full ? 0 : 1.0 / 30 - 0.006)) return;
        var cpuStart = FrameStats.ThreadCPU();
        var dt = double.IsNaN(lastTimestamp) ? 1.0 / 60 : now - lastTimestamp;
        lastTimestamp = now;
        lastFrame = now;
        motion ??= new OrbMotion(inputs.Mood, Random.Shared.NextDouble() * 10);
        var uniforms = motion.Step(dt, inputs, voice?.Reading);
        bool drawn;
        lock (Renderer.Gate)
        {
            if (surface == IntPtr.Zero || target == null) return;
            drawn = Renderer.Draw(uniforms, canvas, target, surface, width, height);
        }
        if (!drawn)
        {
            Fail();
            return;
        }
        if (FrameStats.Enabled) stats.Frame(now, FrameStats.ThreadCPU() - cpuStart, width);

        var settle = inputs.ReduceMotion && motion.IsSettled(inputs);
        lock (sync)
        {
            shared.Last = uniforms;
            shared.LastDrawn = Stopwatch.GetTimestamp();
            if (settle) shared.Paused = true;
        }
        // The display's rate while anything is moving quickly; 30 Hz for slow breathing, where more frames change nothing visible.
        full = motion.WantsFullRate && !inputs.ReduceMotion;
        if (settle) lastTimestamp = double.NaN;
    }
}

/// The live orb's view: a panel whose composition visual shows the orb's drawing surface, hit-test invisible, the orb's own size (its halo
/// spills over its neighbours, as the Mac's does).
public sealed unsafe partial class SamOrbLayerView : Grid
{
    public SamOrbRenderLoop Loop { get; }
    /// Raised on the UI thread once the orb can't be drawn: the control then shows its flat stand-in.
    public event Action? Failed;
    /// Raised twice a second while the orb is in a window, after it has looked at its surroundings (the control checks Windows' animation setting).
    public event Action? Watching;
    /// What the control last told the loop about animation effects.
    public bool ReduceMotionSeen { get; set; }
    private readonly DispatcherQueueTimer watch;
    private CompositionDrawingSurface? surface;
    private CompositionSurfaceBrush? brush;
    private SpriteVisual? sprite;
    private bool dead;
    // One graphics device for the renderer's Direct3D device on each compositor (one per UI thread).
    private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<Compositor, CompositionGraphicsDevice> graphics = [];

    public SamOrbLayerView(SamOrbRenderer renderer)
    {
        Loop = new SamOrbRenderLoop(renderer);
        IsHitTestVisible = false;
        var queue = DispatcherQueue.GetForCurrentThread();
        Loop.Failed += () => queue.TryEnqueue(() =>
        {
            dead = true;
            Detach();
            Failed?.Invoke();
        });
        // A collapsed panel or a minimised window raises no event, so the orb looks at its own surroundings twice a second (only while it is
        // in the window): an orb nobody can see stops drawing.
        watch = queue.CreateTimer();
        watch.Interval = TimeSpan.FromMilliseconds(500);
        watch.Tick += (_, _) =>
        {
            UpdateVisibility();
            Watching?.Invoke();
        };
        SizeChanged += (_, _) => Fit();
        Loaded += (_, _) =>
        {
            if (dead) return;
            SamOrbRenderThread.Add(Loop);
            Fit();
            UpdateVisibility();
            watch.Start();
            if (XamlRoot is { } root) root.Changed += RootChanged;
        };
        Unloaded += (_, _) =>
        {
            watch.Stop();
            if (XamlRoot is { } root) root.Changed -= RootChanged;
            Loop.SetVisible(false);
            SamOrbRenderThread.Remove(Loop);
            Detach();
        };
    }

    /// The window moved to a display of another scale, or was shown or hidden.
    private void RootChanged(XamlRoot sender, XamlRootChangedEventArgs args)
    {
        Fit();
        UpdateVisibility();
    }

    /// Shown, in a window that is: loaded, every ancestor visible, the window not minimised.
    public void UpdateVisibility()
    {
        var shown = !dead && IsLoaded && XamlRoot is { IsHostVisible: true } && ActualWidth >= 1 && ActualHeight >= 1;
        for (DependencyObject? at = this; shown && at is not null; at = VisualTreeHelper.GetParent(at))
        {
            if (at is UIElement { Visibility: not Visibility.Visible }) shown = false;
        }
        Loop.SetVisible(shown);
    }

    private (int Width, int Height) PixelSize()
    {
        var scale = XamlRoot?.RasterizationScale ?? 1;
        return ((int)Math.Max(1, Math.Round(ActualWidth * scale)), (int)Math.Max(1, Math.Round(ActualHeight * scale)));
    }

    private void Fit()
    {
        if (dead || !IsLoaded || ActualWidth < 1 || ActualHeight < 1) return;
        var (w, h) = PixelSize();
        if (surface is null)
        {
            if (!Attach(w, h))
            {
                Log.Error("The orb's surface couldn't be shown; it draws flat instead");
                dead = true;
                Detach();
                Failed?.Invoke();
                return;
            }
            UpdateVisibility();
        }
        else if (!Loop.Resize(w, h))
        {
            dead = true;
            Detach();
            Failed?.Invoke();
            return;
        }
        if (sprite is not null) sprite.Size = new Vector2((float)ActualWidth, (float)ActualHeight);
    }

    /// Makes the drawing surface at `w` × `h` pixels, shows it stretched over this panel, and hands it to the loop.
    private bool Attach(int w, int h)
    {
        try
        {
            var compositor = ElementCompositionPreview.GetElementVisual(this).Compositor;
            if (!graphics.TryGetValue(compositor, out var device))
            {
                device = MakeGraphicsDevice(compositor);
                if (device is null) return false;
                graphics.AddOrUpdate(compositor, device);
            }
            surface = device.CreateDrawingSurface(new Windows.Foundation.Size(w, h), DirectXPixelFormat.B8G8R8A8UIntNormalized, DirectXAlphaMode.Premultiplied);
            brush = compositor.CreateSurfaceBrush(surface);
            brush.Stretch = CompositionStretch.Fill;
            sprite = compositor.CreateSpriteVisual();
            sprite.Brush = brush;
            sprite.Size = new Vector2((float)ActualWidth, (float)ActualHeight);
            ElementCompositionPreview.SetElementChildVisual(this, sprite);
            var iid = new Guid("2D6355C2-AD57-4EAE-92E4-4C3EFF65D578");
            if (Marshal.QueryInterface(((WinRT.IWinRTObject)surface).NativeObject.ThisPtr, in iid, out var interop) < 0) return false;
            try
            {
                return Loop.Attach(interop, w, h);
            }
            finally
            {
                Marshal.Release(interop);
            }
        }
        catch (Exception e)
        {
            Log.Error($"The orb's surface couldn't be made: {e.Message}");
            return false;
        }
    }

    /// `ICompositorInterop::CreateGraphicsDevice` (`Microsoft.UI.Composition.Interop.h`) over the renderer's Direct3D device.
    private CompositionGraphicsDevice? MakeGraphicsDevice(Compositor compositor)
    {
        var iid = new Guid("FAB19398-6D19-4D8A-B752-8F096C396069");
        if (Marshal.QueryInterface(((WinRT.IWinRTObject)compositor).NativeObject.ThisPtr, in iid, out var interop) < 0) return null;
        try
        {
            var create = (delegate* unmanaged[Stdcall]<IntPtr, IntPtr, IntPtr*, int>)(*(IntPtr**)interop)[3];
            IntPtr made;
            if (create(interop, Loop.Renderer.Device, &made) < 0) return null;
            try
            {
                return CompositionGraphicsDevice.FromAbi(made);
            }
            finally
            {
                Marshal.Release(made);
            }
        }
        finally
        {
            Marshal.Release(interop);
        }
    }

    private void Detach()
    {
        if (sprite is not null) ElementCompositionPreview.SetElementChildVisual(this, null);
        Loop.ReleaseSurface();
        sprite?.Dispose();
        brush?.Dispose();
        surface?.Dispose();
        sprite = null;
        brush = null;
        surface = null;
    }

    /// The orb as a picture at this view's size, for `WindowSnapshot`: XAML's `RenderTargetBitmap` can't see a composition visual's content.
    public OrbPicture? SnapshotImage(bool settled = false)
    {
        var (w, h) = PixelSize();
        return Loop.Renderer.Image(Loop.StillUniforms(settled), w, h);
    }
}

/// Dev measurement, off unless asked for: `OPENGRIND_ORB_STATS=1` logs each live orb's frame rate and render-thread CPU every 5 s;
/// `OPENGRIND_ORB_MOOD=speaking` (or another mood) holds every live orb in that state, so each state's cost can be measured in the real app.
public sealed class FrameStats
{
    public static readonly bool Enabled = Environment.GetEnvironmentVariable("OPENGRIND_ORB_STATS") is not null;
    public static readonly SamOrb.MoodType? ForcedMood = Environment.GetEnvironmentVariable("OPENGRIND_ORB_MOOD") is { } name
        ? OrbMotion.Moods.Cast<SamOrb.MoodType?>().FirstOrDefault(m => m.ToString()!.Equals(name, StringComparison.OrdinalIgnoreCase)) : null;

    private double windowStart = double.NaN;
    private int frames;
    private double cpu;

    public void Frame(double time, double frameCPU, int side)
    {
        if (double.IsNaN(windowStart)) windowStart = time;
        frames++;
        cpu += frameCPU;
        if (time - windowStart < 5) return;
        var seconds = time - windowStart;
        Log.Notice(string.Create(System.Globalization.CultureInfo.InvariantCulture,
            $"orb stats: {side} px, {frames / seconds:0.0} fps, render thread CPU {cpu / frames * 1000:0.000} ms/frame ({cpu / seconds * 100:0.00}% of a core)"));
        windowStart = time;
        frames = 0;
        cpu = 0;
    }

    /// CPU time this thread has used, seconds.
    public static double ThreadCPU()
    {
        if (!Enabled) return 0;
        return ThreadTimes(CurrentThread(), out _, out _, out var kernel, out var user)
            ? (kernel + user) / 1e7 : 0;
    }

    [DllImport("kernel32.dll", EntryPoint = "GetThreadTimes")]
    private static extern bool ThreadTimes(IntPtr thread, out long created, out long exited, out long kernel, out long user);

    [DllImport("kernel32.dll", EntryPoint = "GetCurrentThread")]
    private static extern IntPtr CurrentThread();
}
#endif
