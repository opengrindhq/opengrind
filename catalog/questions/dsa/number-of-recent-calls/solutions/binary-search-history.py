from bisect import bisect_left


class RecentCounter:
    def __init__(self):
        self.times = []  # strictly increasing, so it stays sorted

    def ping(self, t):
        self.times.append(t)
        return len(self.times) - bisect_left(self.times, t - 3000)
