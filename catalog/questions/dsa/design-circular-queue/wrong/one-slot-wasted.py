class MyCircularQueue:
    def __init__(self, k):
        self.size = k
        self.items = [0] * k
        self.head = 0
        self.tail = 0  # the next free slot

    def en_queue(self, value):
        if self.is_full():
            return False
        self.items[self.tail] = value
        self.tail = (self.tail + 1) % self.size
        return True

    def de_queue(self):
        if self.is_empty():
            return False
        self.head = (self.head + 1) % self.size
        return True

    def front(self):
        return -1 if self.is_empty() else self.items[self.head]

    def rear(self):
        return -1 if self.is_empty() else self.items[(self.tail - 1) % self.size]

    def is_empty(self):
        return self.head == self.tail

    def is_full(self):
        return (self.tail + 1) % self.size == self.head
