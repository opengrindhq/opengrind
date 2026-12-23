from collections import deque


class MyStack:
    def __init__(self):
        self.queue = deque()  # the newest value is at the front

    def push(self, x):
        self.queue.append(x)
        # Move the older values behind the new one, so the front is always the newest.
        for _ in range(len(self.queue) - 1):
            self.queue.append(self.queue.popleft())

    def pop(self):
        return self.queue.popleft()

    def top(self):
        return self.queue[0]

    def empty(self):
        return not self.queue
