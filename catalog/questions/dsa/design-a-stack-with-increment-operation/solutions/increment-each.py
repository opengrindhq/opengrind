class CustomStack:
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
        count = min(k, len(self.items))  # a short stack has fewer than k items
        for i in range(count):
            self.items[i] += val
