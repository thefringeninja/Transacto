using Serilog.Core;
using Serilog.Events;

namespace Transacto;

internal sealed class FixieSink(TextWriter write) : ILogEventSink {
	public void Emit(LogEvent logEvent) => write.WriteLine(logEvent.RenderMessage(CultureInfo.InvariantCulture));
}
