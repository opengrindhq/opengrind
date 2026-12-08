class FrequencyTracker:
    # Wrong on purpose: when a number gains a copy, its old count is never taken off.
    def __init__(self):
        self.count = {}
        self.numbers_with = {}

    def add(self, number):
        old = self.count.get(number, 0)
        self.count[number] = old + 1
        self.numbers_with[old + 1] = self.numbers_with.get(old + 1, 0) + 1

    def delete_one(self, number):
        old = self.count.get(number, 0)
        if old == 0:
            return
        self.numbers_with[old] -= 1
        if old > 1:
            self.count[number] = old - 1
            self.numbers_with[old - 1] = self.numbers_with.get(old - 1, 0) + 1
        else:
            del self.count[number]

    def has_frequency(self, frequency):
        return self.numbers_with.get(frequency, 0) > 0
