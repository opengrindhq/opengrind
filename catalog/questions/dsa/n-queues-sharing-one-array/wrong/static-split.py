class NQueues:
    # Wrong on purpose: every queue gets a fixed share of the array and never borrows from the others.
    def __init__(self, n: int, s: int):
        self.cap = s // n
        self.items = [[] for _ in range(n)]
        self.heads = [0] * n

    def enqueue(self, x: int, m: int) -> bool:
        if len(self.items[m]) - self.heads[m] >= self.cap:
            return False
        self.items[m].append(x)
        return True

    def dequeue(self, m: int) -> int:
        if self.heads[m] >= len(self.items[m]):
            return -1
        x = self.items[m][self.heads[m]]
        self.heads[m] += 1
        return x
