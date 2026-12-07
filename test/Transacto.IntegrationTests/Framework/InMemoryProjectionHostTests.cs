using System.Text.Json;
using KurrentDB.Client;
using Microsoft.Extensions.Logging.Abstractions;
using Transacto.Framework.Projections;
using Transacto.Integration;
using Transacto.Messages;

namespace Transacto.Framework;

public class InMemoryProjectionHostTests(TextWriter textWriter) : IntegrationTests(textWriter) {
	public record GatedReadModel : MemoryReadModel {
		public int Handled { get; init; }
	}

	private sealed class Plugin : IPluginDescriptor {
		public string Name => "gated";
		public IEnumerable<Type> MessageTypes => [typeof(AccountDefined)];
		public IEnumerable<LinkRelation> LinkRelations => [];
	}

	public async Task the_position_does_not_pass_an_event_before_its_projection_has_run() {
		using var entered = new ManualResetEventSlim();
		using var gate = new ManualResetEventSlim();
		ProjectionState? currentWhileHandlerBlocked = null;
		InMemoryProjectionHost? host = null;

		var database = new InMemoryProjectionDatabase([]);
		host = new InMemoryProjectionHost(new Plugin(), KurrentDBClient, new MessageTypeMapper([typeof(AccountDefined)]),
			database, NullLogger<InMemoryProjectionHost>.Instance,
			new InMemoryProjection<GatedReadModel>((model, e) => {
				if (e is not AccountDefined) {
					return model;
				}

				currentWhileHandlerBlocked = host!.State.Single();
				entered.Set();
				gate.Wait(TimeSpan.FromSeconds(30));
				return model with { Handled = model.Handled + 1 };
			}));

		await host.StartAsync(CancellationToken.None);
		try {
			var write = await KurrentDBClient.AppendToStreamAsync($"gated-{Guid.NewGuid():N}", StreamState.NoStream, [
				new EventData(Uuid.NewUuid(), nameof(AccountDefined),
					JsonSerializer.SerializeToUtf8Bytes(new AccountDefined {
						AccountName = "Cash", AccountNumber = 1000, CashFlowCategory = default
					}, TransactoSerializerOptions.Messages))
			]);

			Assert.True(entered.Wait(TimeSpan.FromSeconds(30)), $"the projection never saw the event; state: {string.Join(";", host.State)}");

			var state = currentWhileHandlerBlocked!.Value;
			Assert.True(state.Current is null || state.Current < write.LogPosition.PreparePosition,
				$"position {state.Current} claims to have reached the event at {write.LogPosition.PreparePosition} " +
				"while its projection was still running");
		} finally {
			gate.Set();
			await host.StopAsync(CancellationToken.None);
		}
	}
}
