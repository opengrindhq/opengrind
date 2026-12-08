from collections import deque
from dataclasses import dataclass


@dataclass(frozen=True)
class Message:
    """One published message: the topic it went to and its body."""

    topic: str
    body: str

    def text(self):
        return f"{self.topic}:{self.body}"


class Mailbox:
    """One subscriber's bounded queue. A full mailbox drops its oldest message, so a publisher never waits."""

    def __init__(self, capacity):
        self.capacity = capacity
        self.waiting = deque()
        self.dropped = 0

    def offer(self, message):
        if len(self.waiting) >= self.capacity:
            self.waiting.popleft()
            self.dropped += 1
        self.waiting.append(message)

    def replace(self, message):
        for index, old in enumerate(self.waiting):
            if old.topic == message.topic:
                del self.waiting[index]
                self.waiting.append(message)
                return
        self.offer(message)

    def take(self):
        return self.waiting.popleft() if self.waiting else None

    def remove_topic(self, topic):
        self.waiting = deque(m for m in self.waiting if m.topic != topic)

    def size(self):
        return len(self.waiting)
