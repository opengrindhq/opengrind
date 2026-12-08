from hashing import Hashing


class Stripes:
    """The locks: one holder and one queue of waiting threads for each stripe."""

    def __init__(self, count):
        self.holders = [None] * count
        self.waiting = [[] for _ in range(count)]

    def stripe_of(self, key):
        return Hashing.of(key) % len(self.holders)

    def blocked(self, thread, key):
        holder = self.holders[self.stripe_of(key)]
        return holder is not None and holder != thread

    def holder(self, key):
        holder = self.holders[self.stripe_of(key)]
        return "" if holder is None else holder

    def acquire(self, thread, key):
        """True if the thread now holds the stripe, False if it was queued."""
        stripe = self.stripe_of(key)
        if self.holders[stripe] is None:
            self.holders[stripe] = thread
            return True
        if self.holders[stripe] == thread:
            return True
        if thread not in self.waiting[stripe]:
            self.waiting[stripe].append(thread)
        return False

    def release(self, thread, key):
        """Frees the stripe if the thread holds it, and returns the thread that got it next."""
        stripe = self.stripe_of(key)
        if self.holders[stripe] != thread:
            return []
        queue = self.waiting[stripe]
        self.holders[stripe] = queue.pop(0) if queue else None
        return [] if self.holders[stripe] is None else [self.holders[stripe]]
