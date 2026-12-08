class ZigzagIterator:
    def __init__(self, v1, v2):
        self.lists = [v1, v2]
        self.pos = [0, 0]
        self.turn = 0

    def has_next(self):
        return self.pos[self.turn] < len(self.lists[self.turn])

    def next(self):
        k = self.turn
        value = self.lists[k][self.pos[k]]
        self.pos[k] += 1
        self.turn = 1 - k
        return value
