class CountIntervals:
    def __init__(self):
        self.total = 0

    def add(self, left, right):
        self.total += right - left + 1

    def count(self):
        return self.total
