from collections import deque


class MyStack:
    def __init__(self):
        self.q1 = deque()  # holds every value, oldest at the front
        self.q2 = deque()  # empty between calls; used to move values out of the way

    def push(self, x):
        self.q1.append(x)

    def pop(self):
        while len(self.q1) > 1:
            self.q2.append(self.q1.popleft())
        value = self.q1.popleft()
        self.q1, self.q2 = self.q2, self.q1
        return value

    def top(self):
        while len(self.q1) > 1:
            self.q2.append(self.q1.popleft())
        value = self.q1[0]
        self.q2.append(self.q1.popleft())
        self.q1, self.q2 = self.q2, self.q1
        return value

    def empty(self):
        return not self.q1
