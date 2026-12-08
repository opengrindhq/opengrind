class Relationships:
    """Who is connected to whom, and which requests are waiting."""

    def __init__(self):
        self.links = {}
        self.requests = {}

    def connected(self, first, second):
        return second in self.links.get(first, set())

    def is_waiting(self, first, second):
        return second in self.requests.get(first, []) or first in self.requests.get(second, [])

    def request(self, sender, receiver):
        self.requests.setdefault(receiver, []).append(sender)

    def take(self, receiver, sender):
        senders = self.requests.get(receiver, [])
        if sender not in senders:
            return False
        senders.remove(sender)
        return True

    def connect(self, first, second):
        self.links.setdefault(first, set()).add(second)
        self.links.setdefault(second, set()).add(first)

    def disconnect(self, first, second):
        if not self.connected(first, second):
            return False
        self.links[first].discard(second)
        self.links[second].discard(first)
        return True

    def friends_of(self, name):
        return sorted(self.links.get(name, set()))

    def pending_for(self, name):
        return list(self.requests.get(name, []))
