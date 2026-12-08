class MaxStack:
    def __init__(self):
        self.items = []

    def push(self, x):
        self.items.append(x)

    def pop(self):
        return self.items.pop()

    def top(self):
        return self.items[-1]

    def peek_max(self):
        return max(self.items)

    def pop_max(self):
        best = max(self.items)
        offset = self.items[::-1].index(best)
        return self.items.pop(len(self.items) - 1 - offset)
