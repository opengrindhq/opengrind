from collections import deque


class HitCounter:
    def __init__(self):
        self.hits = deque()  # hits in arrival order, oldest at the front

    def hit(self, timestamp):
        self.hits.append(timestamp)

    def get_hits(self, timestamp):
        cutoff = timestamp - 300  # a hit at or before this second is too old
        while self.hits and self.hits[0] <= cutoff:
            self.hits.popleft()
        count = len(self.hits)
        return count
