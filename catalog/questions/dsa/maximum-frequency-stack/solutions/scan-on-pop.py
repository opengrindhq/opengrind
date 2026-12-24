class FreqStack:
    def __init__(self):
        self.items = []

    def push(self, val: int) -> None:
        self.items.append(val)

    def pop(self) -> int:
        counts = {}
        for v in self.items:
            counts[v] = counts.get(v, 0) + 1
        copies = [counts[v] for v in self.items]  # copies[i]: how many times items[i] is in the stack
        best = max(copies)
        # The last position holding a most frequent value is the one nearest the top.
        for i in range(len(self.items) - 1, -1, -1):
            if copies[i] == best:
                return self.items.pop(i)
