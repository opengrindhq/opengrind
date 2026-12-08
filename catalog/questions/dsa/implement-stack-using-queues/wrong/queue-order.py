from collections import deque


class MyStack:
    # Wrong on purpose: a plain queue, so pop and top return the oldest value.
    def __init__(self):
        self.queue = deque()

    def push(self, x):
        self.queue.append(x)

    def pop(self):
        return self.queue.popleft()

    def top(self):
        return self.queue[0]

    def empty(self):
        return not self.queue
