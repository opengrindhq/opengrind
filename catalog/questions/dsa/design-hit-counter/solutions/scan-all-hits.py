class HitCounter:
    def __init__(self):
        self.all_hits = []

    def hit(self, timestamp):
        self.all_hits.append(timestamp)

    def get_hits(self, timestamp):
        return sum(1 for t in self.all_hits if timestamp - 300 < t <= timestamp)
