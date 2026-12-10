using Hallo;

namespace Transacto.Framework.Http.Html;

public class ViewContext(LinkRelationCollection linkRelations) {
	public LinkRelationCollection LinkRelations { get; } = linkRelations;
	[System.Diagnostics.CodeAnalysis.SuppressMessage("Naming", "CA1707:Identifiers should not contain underscores", Justification = "HAL reserved property name.")]
	public Link[] _links { get; set; } = [];

	[System.Diagnostics.CodeAnalysis.SuppressMessage("Naming", "CA1707:Identifiers should not contain underscores", Justification = "HAL reserved property name.")]
	public object? _embedded { get; set; }

	public Func<Link, Type> GetTemplatedLink { get; set; } = _ => null!;

	public string? Title { get; set; }
}
