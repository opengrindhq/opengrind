class ZigzagIterator:
    def __init__(self, v1, v2):
        self.lists = [v1, v2]
        self.pos = [0, 0]
        self.turn = 0

    def has_next(self):
        return self.pos[0] < len(self.lists[0]) and self.pos[1] < len(self.lists[1])

    def next(self):
        k = self.turn
        value = self.lists[k][self.pos[k]]
        self.pos[k] += 1
        self.turn = 1 - k
        return value
