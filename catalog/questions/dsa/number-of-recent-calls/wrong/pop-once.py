from collections import deque


class RecentCounter:
    # Wrong on purpose: removes at most one expired request per ping.
    def __init__(self):
        self.recent = deque()

    def ping(self, t):
        self.recent.append(t)
        if self.recent[0] < t - 3000:
            self.recent.popleft()
        return len(self.recent)
