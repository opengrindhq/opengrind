from dataclasses import dataclass
from ledger import Entry

MOST = 9_000_000_000_000_000  # paisa in all the wallets together


@dataclass(frozen=True)
class Pending:
    """A transfer a thread has checked but not yet made, with the source version it saw."""
    source: str
    target: str
    paisa: int
    ref: str
    version: int


class Payments:
    """Checks each request, records failures, and makes the money move as a balanced pair."""

    def __init__(self, wallets, ledger):
        self.wallets = wallets
        self.ledger = ledger
        self.done = set()
        self.failed = []
        self.pending = {}
        self.held = 0

    def top_up(self, wallet_id, card, paisa):
        wallet = self.wallets.find(wallet_id)
        if wallet is None or card not in wallet.cards or paisa <= 0 or paisa > MOST - self.held:
            return False
        self.ledger.post([
            Entry("card:" + card, -paisa, f"to {wallet_id} {paisa}"),
            Entry(wallet_id, paisa, f"topup {paisa} {card}"),
        ])
        wallet.change(paisa)
        self.held += paisa
        return True

    def check(self, source, target, paisa, ref):
        if not ref:
            return "bad-ref"
        if ref in self.done:
            return "duplicate"
        src, dst = self.wallets.find(source), self.wallets.find(target)
        reason = ""
        if src is None or dst is None:
            reason = "no-wallet"
        elif src is dst:
            reason = "same-wallet"
        elif paisa <= 0:
            reason = "bad-amount"
        elif src.balance < paisa:
            reason = "insufficient"
        if reason:
            self.failed.append(f"{ref} {reason}")
        return reason

    def apply(self, source, target, paisa, ref):
        self.ledger.post([
            Entry(source, -paisa, f"out {paisa} {target} {ref}"),
            Entry(target, paisa, f"in {paisa} {source} {ref}"),
        ])
        self.wallets.find(source).change(-paisa)
        self.wallets.find(target).change(paisa)
        self.done.add(ref)

    def transfer(self, source, target, paisa, ref):
        reason = self.check(source, target, paisa, ref)
        if reason:
            return reason
        self.apply(source, target, paisa, ref)
        return "ok"

    def begin_transfer(self, thread, source, target, paisa, ref):
        if thread in self.pending:
            return "busy"
        reason = self.check(source, target, paisa, ref)
        if reason:
            return reason
        self.pending[thread] = Pending(source, target, paisa, ref, self.wallets.find(source).version)
        return "started"

    def commit_transfer(self, thread):
        pending = self.pending.pop(thread, None)
        if pending is None:
            return "no-pending"
        if self.wallets.find(pending.source).version != pending.version:
            return "conflict"
        if pending.ref in self.done:
            return "duplicate"
        self.apply(pending.source, pending.target, pending.paisa, pending.ref)
        return "ok"

    def failures(self):
        return list(self.failed)

    def books_balance(self):
        if self.ledger.total() != 0:
            return False
        return all(self.ledger.sum_of(w.id) == w.balance for w in self.wallets.all())
