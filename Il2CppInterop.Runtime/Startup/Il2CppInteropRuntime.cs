using System;
using AssetRipper.Primitives;
using Il2CppInterop.Common.Host;
using Il2CppInterop.Common.XrefScans;
using Il2CppInterop.Runtime.Injection;
using Il2CppInterop.Runtime.Runtime;
using Il2CppInterop.Runtime.XrefScans;

namespace Il2CppInterop.Runtime.Startup;

public record RuntimeConfiguration
{
    /// <summary>
    /// Kept as <see cref="Version"/> for binary compatibility with BepInEx 6 BE (#793).
    /// Converted to <see cref="AssetRipper.Primitives.UnityVersion"/> internally.
    /// </summary>
    public Version UnityVersion { get; init; }
    public IDetourProvider DetourProvider { get; init; }
}

public sealed class Il2CppInteropRuntime : BaseHost
{
    private Il2CppInteropRuntime()
    {
    }

    public static Il2CppInteropRuntime Instance => GetInstance<Il2CppInteropRuntime>();

    public UnityVersion UnityVersion { get; private init; }

    public IDetourProvider DetourProvider { get; private init; }

    public static Il2CppInteropRuntime Create(RuntimeConfiguration configuration)
    {
        var v = configuration.UnityVersion;
        var unityVersion = v != null
            ? new UnityVersion(
                (ushort)v.Major,
                (ushort)(v.Minor >= 0 ? v.Minor : 0),
                (ushort)(v.Build >= 0 ? v.Build : 0),
                UnityVersionType.Final,
                0)
            : default;

        var res = new Il2CppInteropRuntime
        {
            UnityVersion = unityVersion,
            DetourProvider = configuration.DetourProvider
        };
        SetInstance(res);
        res.AddXrefScanner<Il2CppInteropRuntime, XrefScanImpl>();
        return res;
    }

    public override void Start()
    {
        UnityVersionHandler.RecalculateHandlers();
        base.Start();
    }
}
