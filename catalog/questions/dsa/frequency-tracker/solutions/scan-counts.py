class FrequencyTracker:
    def __init__(self):
        self.count = {}  # number -> how many copies it has

    def add(self, number):
        self.count[number] = self.count.get(number, 0) + 1

    def delete_one(self, number):
        copies = self.count.get(number, 0)
        if copies > 0:
            self.count[number] = copies - 1

    def has_frequency(self, frequency):
        for number, copies in self.count.items():
            if copies == frequency:
                return True
        return False
