class FrequencyTracker:
    def __init__(self):
        self.count = {}  # number -> how many copies it has

    def add(self, number):
        self.count[number] = self.count.get(number, 0) + 1

    def delete_one(self, number):
        if self.count.get(number, 0) > 0:
            self.count[number] -= 1

    def has_frequency(self, frequency):
        return any(c == frequency for c in self.count.values())
