using Microsoft.AspNetCore.Http;
using Transacto.Framework.Http;

namespace Transacto.Framework;

public class DocumentRevisionTests {
	private static async Task<int?> Bind(params string[] ifMatch) {
		var context = new DefaultHttpContext();
		if (ifMatch.Length > 0) {
			context.Request.Headers.IfMatch = ifMatch;
		}

		return (await DocumentRevision.BindAsync(context))!.Value.Value switch {
			Some<int> { Value: var revision } => revision,
			_ => null
		};
	}

	[AutoFixtureData]
	public async Task QuotedEtagBindsToRevision(int revision) =>
		Assert.Equal(revision, await Bind($"\"{revision}\""));

	[AutoFixtureData]
	public async Task BareEtagBindsToRevision(int revision) =>
		Assert.Equal(revision, await Bind(revision.ToString(CultureInfo.InvariantCulture)));

	public async Task MissingHeaderBindsToNone() => Assert.Null(await Bind());

	public async Task UnparseableEtagBindsToNone() => Assert.Null(await Bind("\"abc\""));

	public async Task MultipleEtagsBindToNone() => Assert.Null(await Bind("\"5\"", "\"6\""));
}
