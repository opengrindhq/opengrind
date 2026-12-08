from collections import deque


class ZigzagIterator:
    def __init__(self, v1, v2):
        self.line = deque((lst, 0) for lst in (v1, v2) if len(lst) > 0)

    def has_next(self):
        return len(self.line) > 0

    def next(self):
        lst, pos = self.line.popleft()
        if pos + 1 < len(lst):
            self.line.append((lst, pos + 1))
        return lst[pos]
