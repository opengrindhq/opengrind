from dataclasses import dataclass

NO_DEADLINE = -1


@dataclass(frozen=True)
class Waiter:
    thread: str
    item: object  # the item a producer holds, or None for a consumer
    seq: int
    deadline: int


class WaitList:
    """The threads waiting on one side, oldest first."""

    def __init__(self):
        self.waiters = []

    def add(self, waiter):
        self.waiters.append(waiter)

    def poll(self):
        return self.waiters.pop(0) if self.waiters else None

    def has(self, thread):
        return any(w.thread == thread for w in self.waiters)

    def remove(self, thread):
        for index, waiter in enumerate(self.waiters):
            if waiter.thread == thread:
                return self.waiters.pop(index)
        return None

    def expire(self, now):
        gone, kept = [], []
        for waiter in self.waiters:
            if waiter.deadline != NO_DEADLINE and waiter.deadline <= now:
                gone.append(waiter)
            else:
                kept.append(waiter)
        self.waiters = kept
        return gone

    def all(self):
        return list(self.waiters)

    def drain(self):
        everyone = list(self.waiters)
        self.waiters = []
        return everyone

    def is_empty(self):
        return not self.waiters


class WakeLog:
    """The lines for threads woken since they were last read."""

    def __init__(self):
        self.lines = []

    def add(self, line):
        self.lines.append(line)

    def drain(self):
        out = list(self.lines)
        self.lines = []
        return out
