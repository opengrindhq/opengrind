class CustomStack:
    def __init__(self, max_size):
        self.max_size = max_size
        self.items = []
        self.extra = []  # extra[i] is owed to the item at position i and to every item below it

    def push(self, x):
        if len(self.items) < self.max_size:
            self.items.append(x)
            self.extra.append(0)

    def pop(self):
        if not self.items:
            return -1
        amount = self.extra.pop()
        value = self.items.pop() + amount
        if self.extra:
            self.extra[-1] += amount  # the items below are still owed it
        return value

    def increment(self, k, val):
        if self.items:
            spot = min(k, len(self.items)) - 1  # the highest item this increment reaches
            self.extra[spot] += val
