from collections import deque


class FirstUnique:
    def __init__(self, nums):
        self.count = {}
        self.line = deque()
        for value in nums:
            self.count[value] = self.count.get(value, 0) + 1
            self.line.append(value)

    def show_first_unique(self):
        while self.line and self.count[self.line[0]] > 1:
            self.line.popleft()
        return self.line[0] if self.line else -1

    def add(self, value):
        if value not in self.count:
            self.count[value] = 1
            self.line.append(value)
