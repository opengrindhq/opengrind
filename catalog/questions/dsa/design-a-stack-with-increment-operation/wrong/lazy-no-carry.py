class CustomStack:
    # Wrong on purpose: pops the top item with its own entry, but never passes that entry down.
    def __init__(self, max_size):
        self.max_size = max_size
        self.items = []
        self.extra = []

    def push(self, x):
        if len(self.items) < self.max_size:
            self.items.append(x)
            self.extra.append(0)

    def pop(self):
        if not self.items:
            return -1
        amount = self.extra.pop()
        return self.items.pop() + amount

    def increment(self, k, val):
        if self.items:
            self.extra[min(k, len(self.items)) - 1] += val
