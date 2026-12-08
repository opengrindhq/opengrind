class FreqStack:
    def __init__(self):
        self.items = []

    def push(self, val: int) -> None:
        self.items.append(val)

    def pop(self) -> int:
        counts = {}
        for v in self.items:
            counts[v] = counts.get(v, 0) + 1
        best = max(counts.values())
        # The last position holding a most frequent value is the one nearest the top.
        for i in range(len(self.items) - 1, -1, -1):
            if counts[self.items[i]] == best:
                return self.items.pop(i)
