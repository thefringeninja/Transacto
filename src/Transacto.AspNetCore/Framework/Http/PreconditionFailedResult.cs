namespace Transacto.Framework.Http;

internal sealed class PreconditionFailedResult : IResult {
	public Task ExecuteAsync(HttpContext context) {
		context.Response.StatusCode = 412;
		return Task.CompletedTask;
	}
}
