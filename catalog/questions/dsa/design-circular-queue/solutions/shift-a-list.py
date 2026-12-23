class MyCircularQueue:
    def __init__(self, k):
        self.size = k
        self.items = []

    def en_queue(self, value):
        if self.is_full():
            return False
        self.items.append(value)
        return True

    def de_queue(self):
        if self.is_empty():
            return False
        self.items.pop(0)  # every other item moves one place left
        return True

    def front(self):
        return self.items[0] if self.items else -1

    def rear(self):
        return self.items[-1] if self.items else -1

    def is_empty(self):
        return not self.items

    def is_full(self):
        return len(self.items) == self.size
