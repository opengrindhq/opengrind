class RecentCounter:
    # Wrong on purpose: the range leaves out its oldest allowed time.
    def __init__(self):
        self.recent = []

    def ping(self, t):
        self.recent.append(t)
        self.recent = [x for x in self.recent if x > t - 3000]
        return len(self.recent)
