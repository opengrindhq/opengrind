from collections import deque


class RecentCounter:
    def __init__(self):
        self.recent = deque()  # the times still in range, oldest at the front

    def ping(self, t):
        start = t - 3000  # the oldest time that still counts
        self.recent.append(t)
        while self.recent[0] < start:
            self.recent.popleft()
        count = len(self.recent)
        return count
