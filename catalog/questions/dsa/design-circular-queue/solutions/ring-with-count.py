class MyCircularQueue:
    def __init__(self, k):
        self.size = k
        self.items = [0] * k
        self.head = 0
        self.count = 0

    def en_queue(self, value):
        if self.is_full():
            return False
        slot = (self.head + self.count) % self.size  # the first free slot, wrapped past the end
        self.items[slot] = value
        self.count += 1
        return True

    def de_queue(self):
        if self.is_empty():
            return False
        self.head = (self.head + 1) % self.size
        self.count -= 1
        return True

    def front(self):
        return -1 if self.is_empty() else self.items[self.head]

    def rear(self):
        if self.is_empty():
            return -1
        back = (self.head + self.count - 1) % self.size
        return self.items[back]

    def is_empty(self):
        return self.count == 0

    def is_full(self):
        return self.count == self.size
