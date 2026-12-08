class ZigzagIterator:
    def __init__(self, v1, v2):
        self.items = []
        i = 0
        j = 0
        turn = 0
        while i < len(v1) or j < len(v2):
            if (turn == 0 and i < len(v1)) or j >= len(v2):
                self.items.append(v1[i])
                i += 1
            else:
                self.items.append(v2[j])
                j += 1
            turn = 1 - turn
        self.pos = 0

    def has_next(self):
        return self.pos < len(self.items)

    def next(self):
        value = self.items[self.pos]
        self.pos += 1
        return value
