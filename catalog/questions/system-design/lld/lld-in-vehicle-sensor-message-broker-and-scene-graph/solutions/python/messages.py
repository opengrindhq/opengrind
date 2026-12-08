from collections import deque
from dataclasses import dataclass


@dataclass(frozen=True)
class Message:
    """One reading on one topic."""
    topic: str
    seq: int
    value: int

    def text(self):
        return f'{self.topic}:{self.seq}:{self.value}'


class Subscriber:
    """A name, its topics and its own bounded queue, which decides how a new reading enters."""

    def __init__(self, name, capacity):
        self.name = name
        self.capacity = capacity
        self.priority = 0
        self.latest_only = False
        self.dropped = 0
        self.topics = set()
        self.queue = deque()

    def offer(self, message):
        if self.latest_only:
            kept = deque(m for m in self.queue if m.topic != message.topic)
            self.dropped += len(self.queue) - len(kept)
            self.queue = kept
        if len(self.queue) >= self.capacity:
            self.queue.popleft()
            self.dropped += 1
        self.queue.append(message)

    def take(self):
        return self.queue.popleft() if self.queue else None

    def pending(self):
        return len(self.queue)
