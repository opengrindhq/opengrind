from dataclasses import dataclass


@dataclass(frozen=True)
class Entry:
    """One side of a movement of money: an account, a signed amount and the history line."""
    account: str
    paisa: int
    line: str


class Ledger:
    """Takes only balanced batches of entries, so money is never recorded in halves."""

    def __init__(self):
        self.entries = []

    def post(self, batch):
        if not batch or sum(e.paisa for e in batch) != 0:
            return False
        self.entries.extend(batch)
        return True

    def history(self, account):
        return [e.line for e in self.entries if e.account == account]

    def sum_of(self, account):
        return sum(e.paisa for e in self.entries if e.account == account)

    def total(self):
        return sum(e.paisa for e in self.entries)
