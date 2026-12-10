namespace Transacto.Testing;

internal sealed class FactEqualityComparer : IEqualityComparer<Fact> {
	private readonly IFactComparer _comparer;

	public FactEqualityComparer(IFactComparer comparer) {
		ArgumentNullException.ThrowIfNull(comparer);
		_comparer = comparer;
	}

	public bool Equals(Fact x, Fact y) {
		return !_comparer.Compare(x, y).Any();
	}

	public int GetHashCode(Fact obj) {
		return obj.GetHashCode();
	}
}
