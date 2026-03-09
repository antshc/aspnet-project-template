using LightBDD.Framework.Notification;
using Serilog;

namespace Tests.SharedKernel.Api.LightBDD;

public class SerilogLightBDDProgressNotifier : DefaultProgressNotifier
{
    public SerilogLightBDDProgressNotifier()
        : base(message => Log.Logger.Information(message))
    {
    }
}
