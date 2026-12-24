class HitCounter:
    def __init__(self):
        self.hits = []  # every hit ever recorded

    def hit(self, timestamp):
        self.hits.append(timestamp)

    def get_hits(self, timestamp):
        cutoff = timestamp - 300  # a hit at or before this second is too old
        count = 0
        for t in self.hits:
            if cutoff < t <= timestamp:
                count += 1
        return count
