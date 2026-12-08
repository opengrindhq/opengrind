class FirstUnique:
    def __init__(self, nums):
        self.line = list(nums)

    def show_first_unique(self):
        counts = {}
        for value in self.line:
            counts[value] = counts.get(value, 0) + 1
        for value in self.line:
            if counts[value] == 1:
                return value
        return -1

    def add(self, value):
        self.line.append(value)
