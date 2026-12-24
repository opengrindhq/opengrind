from bisect import bisect_left


class RecentCounter:
    def __init__(self):
        self.times = []  # strictly increasing, so it stays sorted

    def ping(self, t):
        start = t - 3000  # the oldest time that still counts
        self.times.append(t)
        old = bisect_left(self.times, start)  # how many times are before start
        count = len(self.times) - old
        return count
