class FirstUnique:
    def __init__(self, nums):
        self.count = {}
        self.uniques = []  # unique values in the order they became unique
        for value in nums:
            self.add(value)

    def show_first_unique(self):
        return self.uniques[-1] if self.uniques else -1

    def add(self, value):
        self.count[value] = self.count.get(value, 0) + 1
        if self.count[value] == 1:
            self.uniques.append(value)
        elif value in self.uniques:
            self.uniques.remove(value)
