from collections import deque


class FirstUnique:
    def __init__(self, nums):
        self.count = {}
        self.line = deque()
        for value in nums:
            self.add(value)

    def show_first_unique(self):
        if self.line and self.count[self.line[0]] == 1:
            return self.line[0]
        return -1

    def add(self, value):
        self.count[value] = self.count.get(value, 0) + 1
        self.line.append(value)
