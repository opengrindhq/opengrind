class Waitlist:
    """The orders waiting for one slot, first come first served."""

    def __init__(self):
        self.queue = []

    def add(self, order):
        self.queue.append(order)

    def remove(self, order):
        if order in self.queue:
            self.queue.remove(order)
            return True
        return False

    def poll(self):
        return self.queue.pop(0) if self.queue else None

    def names(self):
        return list(self.queue)
