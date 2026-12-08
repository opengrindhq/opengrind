class NStacks:
    def __init__(self, n: int, s: int):
        # Wrong on purpose: slots are handed out in order, and a pop never gives one back.
        self.size = s
        self.used = 0
        self.stacks = [[] for _ in range(n)]

    def push(self, x: int, m: int) -> bool:
        if self.used >= self.size:
            return False
        self.used += 1
        self.stacks[m].append(x)
        return True

    def pop(self, m: int) -> int:
        if not self.stacks[m]:
            return -1
        return self.stacks[m].pop()
