class MyCircularQueue:
    def __init__(self, k):
        self.size = k
        self.items = [0] * k
        self.head = 0
        self.count = 0

    def en_queue(self, value):
        if self.count == self.size:
            return False
        self.items[(self.head + self.count) % self.size] = value
        self.count += 1
        return True

    def de_queue(self):
        if self.count == 0:
            return False
        self.head = (self.head + 1) % self.size
        self.count -= 1
        return True

    def front(self):
        return -1 if self.count == 0 else self.items[self.head]

    def rear(self):
        return self.items[(self.head + self.count - 1) % self.size]

    def is_empty(self):
        return self.count == 0

    def is_full(self):
        return self.count == self.size
