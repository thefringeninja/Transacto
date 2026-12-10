using Microsoft.Extensions.Logging.Abstractions;

namespace Transacto.Framework;

public static partial class LoggingExtensions {
	public static IMessageHandlerBuilder<T, TReturn> Log<T, TReturn>(
		this IMessageHandlerBuilder<T, TReturn> builder,
		ILogger? logger = null) where T : class {
		logger ??= NullLogger.Instance;

		return builder.Pipe(next => async (m, ct) => {
			if (logger.IsEnabled(LogLevel.Information)) {
				LogMessage(logger, m.ToString());
			}

			try {
				return await next(m, ct);
			} catch (Exception ex) {
				if (logger.IsEnabled(LogLevel.Error)) {
					LogErrorHandlingMessage(logger, ex, m.ToString());
				}

				throw;
			}
		});
	}

	[LoggerMessage(LogLevel.Debug, "{message}")]
	static partial void LogMessage(ILogger logger, string? message);

	[LoggerMessage(LogLevel.Error, "Error handling message {message}")]
	static partial void LogErrorHandlingMessage(ILogger logger, Exception ex, string? message);
}
