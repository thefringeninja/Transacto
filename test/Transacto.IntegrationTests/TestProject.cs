using Fixie;

namespace Transacto;

public partial class TestProject {
	partial class TestDiscovery {
		public TestDiscovery() : this(
			concreteClasses => concreteClasses
				.Where(x => x.Name.EndsWith("Tests", StringComparison.Ordinal)),
			publicMethods => publicMethods
				.Where(x => !x.IsStatic)
				.Where(x => !LifecycleMethods.Contains(x.Name))) {
		}
	}

	partial class Execution {
		public Task Run(TestSuite testSuite) => Task.WhenAll(AllTests(testSuite));
	};
}
