class CustomStack:
    # Wrong on purpose: increments the top k items instead of the bottom k.
    def __init__(self, max_size):
        self.max_size = max_size
        self.items = []

    def push(self, x):
        if len(self.items) < self.max_size:
            self.items.append(x)

    def pop(self):
        if not self.items:
            return -1
        return self.items.pop()

    def increment(self, k, val):
        for i in range(max(0, len(self.items) - k), len(self.items)):
            self.items[i] += val
