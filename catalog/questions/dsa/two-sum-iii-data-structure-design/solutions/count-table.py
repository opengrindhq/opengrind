class TwoSum:
    def __init__(self):
        self.counts = {}

    def add(self, number):
        self.counts[number] = self.counts.get(number, 0) + 1

    def find(self, value):
        for x, c in self.counts.items():
            y = value - x
            if y == x:
                if c >= 2:
                    return True
            elif y in self.counts:
                return True
        return False
