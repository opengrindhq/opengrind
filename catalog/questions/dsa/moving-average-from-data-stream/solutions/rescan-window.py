class MovingAverage:
    def __init__(self, size):
        self.size = size
        self.values = []

    def next(self, val):
        self.values.append(val)
        window = self.values[-self.size:]
        total = 0
        for v in window:
            total += v
        held = len(window)
        return total / held
