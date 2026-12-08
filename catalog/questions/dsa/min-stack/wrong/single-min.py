class MinStack:
    # Wrong on purpose: one variable holds the smallest value, and pop never updates it.
    def __init__(self):
        self.values = []
        self.low = None

    def push(self, val):
        self.values.append(val)
        if self.low is None or val < self.low:
            self.low = val

    def pop(self):
        self.values.pop()

    def top(self):
        return self.values[-1]

    def get_min(self):
        return self.low
