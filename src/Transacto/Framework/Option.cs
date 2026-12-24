namespace Transacto.Framework;

public readonly struct None;

public readonly record struct Some<T>(T Value) {
	public static implicit operator Some<T>(T value) => new(value);
}

public static class Option {
	public static Option<T> None<T>() => Option<T>.None;
	public static Option<T> Some<T>(T value) => new Some<T>(value);
}

public readonly union Option<T>(None, Some<T>) {
	[System.Diagnostics.CodeAnalysis.SuppressMessage("Performance", "CA1805:Do not initialize unnecessarily", Justification = "default(Option<T>) is not None; the union must hold a None value.")]
	public static readonly Option<T> None = new None();
	[System.Diagnostics.CodeAnalysis.SuppressMessage("Design", "CA1000:Do not declare static members on generic types", Justification = "Option<T>.Some is the public construction API.")]
	public static Option<T> Some(T value) => new Some<T>(value);
	public bool IsNone => Value is None;
	public bool IsSome => Value is Some<T>;
}
