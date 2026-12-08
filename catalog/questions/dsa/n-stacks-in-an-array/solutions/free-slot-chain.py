class NStacks:
    def __init__(self, n: int, s: int):
        self.values = [0] * s
        # next[i] is the slot beneath slot i in its stack, or the next free slot when i is unused.
        self.next = list(range(1, s)) + [-1]
        self.top = [-1] * n
        self.free = 0

    def push(self, x: int, m: int) -> bool:
        if self.free == -1:
            return False
        slot = self.free
        self.free = self.next[slot]
        self.values[slot] = x
        self.next[slot] = self.top[m]
        self.top[m] = slot
        return True

    def pop(self, m: int) -> int:
        slot = self.top[m]
        if slot == -1:
            return -1
        self.top[m] = self.next[slot]
        self.next[slot] = self.free
        self.free = slot
        return self.values[slot]
