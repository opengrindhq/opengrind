from dataclasses import dataclass


@dataclass
class Entry:
    key: str
    value: str
    expires_at: int
    last_used: int

    def live(self, now):
        return now < self.expires_at


class Flight:
    """One load in progress: who is loading, and who waits."""

    def __init__(self, loader):
        self.loader = loader
        self.waiters = []
