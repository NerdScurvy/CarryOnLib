using System;
using System.Reflection;
using Vintagestory.API.Common;

namespace CarryOnLib.Tests.Fakes;

public class ApiDispatchProxy : DispatchProxy
{
    public ILogger? Logger { get; set; }

    protected override object? Invoke(MethodInfo? targetMethod, object?[]? args)
    {
        if (targetMethod == null) throw new NotImplementedException();

        if (targetMethod.Name == "get_Logger")
            return Logger;

        if (targetMethod.ReturnType == typeof(void))
            return null;

        if (targetMethod.ReturnType.IsValueType)
            return Activator.CreateInstance(targetMethod.ReturnType);

        return null;
    }

    public static ICoreAPI Create(ILogger logger)
    {
        var proxy = DispatchProxy.Create<ICoreAPI, ApiDispatchProxy>();
        ((ApiDispatchProxy)(object)proxy).Logger = logger;
        return proxy;
    }
}
