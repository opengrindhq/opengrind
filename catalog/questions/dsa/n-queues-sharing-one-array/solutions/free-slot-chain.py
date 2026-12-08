class NQueues:
    def __init__(self, n: int, s: int):
        self.values = [0] * s
        self.next = list(range(1, s)) + [-1]
        self.free = 0
        self.head = [-1] * n
        self.tail = [-1] * n

    def enqueue(self, x: int, m: int) -> bool:
        if self.free == -1:
            return False
        slot = self.free
        self.free = self.next[slot]
        self.values[slot] = x
        self.next[slot] = -1
        if self.tail[m] == -1:
            self.head[m] = slot
        else:
            self.next[self.tail[m]] = slot
        self.tail[m] = slot
        return True

    def dequeue(self, m: int) -> int:
        slot = self.head[m]
        if slot == -1:
            return -1
        x = self.values[slot]
        self.head[m] = self.next[slot]
        if self.head[m] == -1:
            self.tail[m] = -1
        self.next[slot] = self.free
        self.free = slot
        return x
