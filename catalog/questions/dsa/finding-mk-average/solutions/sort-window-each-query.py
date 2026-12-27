from collections import deque


class MKAverage:
    def __init__(self, m, k):
        self.m = m
        self.k = k
        self.window = deque()

    def add_element(self, num):
        self.window.append(num)
        if len(self.window) > self.m:
            self.window.popleft()

    def calculate_m_k_average(self):
        if len(self.window) < self.m:
            return -1
        ordered = sorted(self.window)
        kept = ordered[self.k:self.m - self.k]
        middle = sum(kept)
        return middle // len(kept)
