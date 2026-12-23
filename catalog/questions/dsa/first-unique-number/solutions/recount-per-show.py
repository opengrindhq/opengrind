class FirstUnique:
    def __init__(self, nums):
        self.line = list(nums)  # every value in arrival order

    def show_first_unique(self):
        counts = {}
        for value in self.line:
            counts[value] = counts.get(value, 0) + 1
        for i in range(len(self.line)):
            if counts[self.line[i]] == 1:
                return self.line[i]
        return -1

    def add(self, value):
        self.line.append(value)
