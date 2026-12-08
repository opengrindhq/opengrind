class MovingAverage:
    def __init__(self, size):
        self.total = 0
        self.count = 0

    def next(self, val):
        self.total += val
        self.count += 1
        return self.total / self.count
