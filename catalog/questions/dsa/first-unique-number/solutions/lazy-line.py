from collections import deque


class FirstUnique:
    def __init__(self, nums):
        self.count = {}
        self.line = deque()  # every value in arrival order; repeated ones are dropped from the front
        for value in nums:
            self.add(value)

    def show_first_unique(self):
        while self.line and self.count[self.line[0]] > 1:
            dropped = self.line.popleft()  # a repeat never becomes unique again
        return self.line[0] if self.line else -1

    def add(self, value):
        self.count[value] = self.count.get(value, 0) + 1
        self.line.append(value)
