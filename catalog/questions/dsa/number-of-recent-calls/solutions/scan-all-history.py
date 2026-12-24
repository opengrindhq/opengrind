class RecentCounter:
    def __init__(self):
        self.times = []  # every request ever made

    def ping(self, t):
        start = t - 3000  # the oldest time that still counts
        self.times.append(t)
        count = 0
        for x in self.times:
            if x >= start:
                count += 1
        return count
