using TerraFX.Interop.DirectX;
using TerraFX.Interop.Windows;
using static TerraFX.Interop.DirectX.DirectX;
using static TerraFX.Interop.Windows.Windows;

namespace OpenGrind.App;

/// Whether Windows draws this PC's windows without a GPU: its first adapter is the software one (Microsoft Basic Render Driver, or any
/// adapter flagged software), as in a VM with a display-only driver or a PC whose graphics driver is missing. The compositor then draws
/// every frame of every animation on the CPU: idle on Home that was about half a core even with the dashes off the UI thread. Such a PC
/// counts as low-end (`AppModel.ReducesAnimations`). No twin: every Mac has a Metal GPU.
internal static unsafe class GraphicsAdapter
{
    public static bool DrawsInSoftware()
    {
        try
        {
            IDXGIFactory1* factory;
            if (CreateDXGIFactory1(__uuidof<IDXGIFactory1>(), (void**)&factory).FAILED) return false;
            try
            {
                IDXGIAdapter1* adapter;
                if (factory->EnumAdapters1(0, &adapter).FAILED) return false;
                try
                {
                    DXGI_ADAPTER_DESC1 desc;
                    if (adapter->GetDesc1(&desc).FAILED) return false;
                    return (desc.Flags & (uint)DXGI_ADAPTER_FLAG.DXGI_ADAPTER_FLAG_SOFTWARE) != 0 || (desc.VendorId == 0x1414 && desc.DeviceId == 0x8C);
                }
                finally { adapter->Release(); }
            }
            finally { factory->Release(); }
        }
        catch (Exception e)
        {
            Log.Error($"Graphics adapter: {e.Message}");
            return false;
        }
    }
}
