from collections import OrderedDict


class OrderedQueue:
    # Wrong on purpose: dequeue removes the newest value, so the queue acts like a stack.
    def __init__(self):
        self.items = OrderedDict()

    def enqueue(self, value: int) -> bool:
        if value in self.items:
            return False
        self.items[value] = True
        return True

    def dequeue(self) -> int:
        if not self.items:
            return -1
        value, _ = self.items.popitem()
        return value

    def contains(self, value: int) -> bool:
        return value in self.items
