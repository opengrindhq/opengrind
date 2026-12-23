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
        at = len(self.items) - 1
        while self.items[at] != best:  # from the top down, so the copy nearest the top is found first
            at -= 1
        return self.items.pop(at)
