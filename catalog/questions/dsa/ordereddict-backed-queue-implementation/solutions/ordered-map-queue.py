from collections import OrderedDict


class OrderedQueue:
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
        front = next(iter(self.items))
        del self.items[front]
        return front

    def contains(self, value: int) -> bool:
        return value in self.items
