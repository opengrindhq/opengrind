class NStacks:
    def __init__(self, n: int, s: int):
        # Each entry is None when empty, or (value, stack, push order).
        self.slots = [None] * s
        self.order = 0

    def push(self, x: int, m: int) -> bool:
        for i in range(len(self.slots)):
            if self.slots[i] is None:
                self.slots[i] = (x, m, self.order)
                self.order += 1
                return True
        return False

    def pop(self, m: int) -> int:
        best = -1
        best_order = -1
        for i, slot in enumerate(self.slots):
            if slot is not None and slot[1] == m and slot[2] > best_order:
                best = i
                best_order = slot[2]
        if best == -1:
            return -1
        value = self.slots[best][0]
        self.slots[best] = None
        return value
