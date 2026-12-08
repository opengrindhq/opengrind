from collections import deque


class MyStack:
    # Wrong on purpose: top returns the last value pushed, even after a pop has removed it.
    def __init__(self):
        self.queue = deque()
        self.last = None

    def push(self, x):
        self.queue.append(x)
        for _ in range(len(self.queue) - 1):
            self.queue.append(self.queue.popleft())
        self.last = x

    def pop(self):
        return self.queue.popleft()

    def top(self):
        return self.last

    def empty(self):
        return not self.queue
