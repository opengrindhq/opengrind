# Wrong on purpose: a repeated number is never accepted as its own partner.
class TwoSum:
    def __init__(self):
        self.seen = set()

    def add(self, number):
        self.seen.add(number)

    def find(self, value):
        for x in self.seen:
            y = value - x
            if y != x and y in self.seen:
                return True
        return False
