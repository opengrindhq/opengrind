from collections import deque


class MyStack:
    def __init__(self):
        self.q1 = deque()  # holds every value, oldest at the front
        self.q2 = deque()  # empty between calls; takes the older values out of the way

    def push(self, x):
        self.q1.append(x)

    def _move_older(self):
        # The last value left in q1 is the newest one.
        while len(self.q1) > 1:
            self.q2.append(self.q1.popleft())

    def pop(self):
        self._move_older()
        value = self.q1.popleft()
        self.q1, self.q2 = self.q2, self.q1
        return value

    def top(self):
        self._move_older()
        value = self.q1[0]
        # The newest value stays in the stack, so it goes behind the older ones again.
        self.q2.append(self.q1.popleft())
        self.q1, self.q2 = self.q2, self.q1
        return value

    def empty(self):
        return not self.q1
