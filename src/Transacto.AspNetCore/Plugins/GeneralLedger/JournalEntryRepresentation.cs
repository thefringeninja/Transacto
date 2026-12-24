using Hallo;

namespace Transacto.Plugins.GeneralLedger;

internal sealed class JournalEntryRepresentation : Hal<JournalLedgerEntry>, IHalState<JournalLedgerEntry> {
	public object StateFor(JournalLedgerEntry resource) => resource;
}
