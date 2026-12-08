# Wrong on purpose: a single stored number may pair with itself.
class TwoSum:
    def __init__(self):
        self.seen = set()

    def add(self, number):
        self.seen.add(number)

    def find(self, value):
        for x in self.seen:
            if value - x in self.seen:
                return True
        return False
