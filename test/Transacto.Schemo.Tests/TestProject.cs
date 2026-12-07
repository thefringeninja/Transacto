using Fixie;

namespace Transacto.Schemo.Tests;

// Fixie's defaults: concrete classes named *Tests, public instance methods as tests.
sealed class TestProject : ITestProject {
	public void Configure(TestConfiguration configuration, TestEnvironment environment) =>
		configuration.Conventions.Add<DefaultDiscovery, DefaultExecution>();
}
