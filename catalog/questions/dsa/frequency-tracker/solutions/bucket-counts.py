class FrequencyTracker:
    def __init__(self):
        self.count = {}  # number -> how many copies it has
        self.numbers_with = {}  # copies -> how many numbers have exactly that many

    def add(self, number):
        old = self.count.get(number, 0)
        if old:
            self.numbers_with[old] -= 1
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
