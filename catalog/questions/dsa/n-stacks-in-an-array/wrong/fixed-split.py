class NStacks:
    def __init__(self, n: int, s: int):
        # Wrong on purpose: each stack gets an equal fixed share of the slots.
        self.cap = s // n
        self.stacks = [[] for _ in range(n)]

    def push(self, x: int, m: int) -> bool:
        if len(self.stacks[m]) >= self.cap:
            return False
        self.stacks[m].append(x)
        return True

    def pop(self, m: int) -> int:
        if not self.stacks[m]:
            return -1
        return self.stacks[m].pop()
