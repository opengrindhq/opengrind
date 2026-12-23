from collections import deque


class ZigzagIterator:
    def __init__(self, v1, v2):
        self.lists = [v1, v2]
        self.line = deque()  # (which list, position of its next value)
        for which in range(2):
            if len(self.lists[which]) > 0:
                self.line.append((which, 0))

    def has_next(self):
        return len(self.line) > 0

    def next(self):
        which, pos = self.line.popleft()
        value = self.lists[which][pos]
        # Back in line only if the list still has a value to give.
        if pos + 1 < len(self.lists[which]):
            self.line.append((which, pos + 1))
        return value
