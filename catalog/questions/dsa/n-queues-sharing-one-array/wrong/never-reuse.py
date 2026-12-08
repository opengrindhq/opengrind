class NQueues:
    # Wrong on purpose: counts every enqueue ever made, so slots freed by dequeues are never reused.
    def __init__(self, n: int, s: int):
        self.s = s
        self.used = 0
        self.items = [[] for _ in range(n)]
        self.heads = [0] * n

    def enqueue(self, x: int, m: int) -> bool:
        if self.used >= self.s:
            return False
        self.used += 1
        self.items[m].append(x)
        return True

    def dequeue(self, m: int) -> int:
        if self.heads[m] >= len(self.items[m]):
            return -1
        x = self.items[m][self.heads[m]]
        self.heads[m] += 1
        return x
