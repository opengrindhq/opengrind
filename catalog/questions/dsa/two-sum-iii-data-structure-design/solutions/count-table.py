class TwoSum:
    def __init__(self):
        self.counts = {}

    def add(self, number):
        self.counts[number] = self.counts.get(number, 0) + 1

    def find(self, value):
        for x, copies in self.counts.items():
            partner = value - x
            if partner == x:
                if copies >= 2:
                    return True
            elif partner in self.counts:
                return True
        return False
