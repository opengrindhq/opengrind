class MyCircularDeque:
    def __init__(self, k):
        self.k = k
        self.slots = [0] * k
        self.head = 0  # slot of the front item
        self.size = 0

    def insert_front(self, value):
        if self.is_full():
            return False
        self.head = (self.head - 1) % self.k
        self.slots[self.head] = value
        self.size += 1
        return True

    def insert_last(self, value):
        if self.is_full():
            return False
        self.slots[(self.head + self.size) % self.k] = value
        self.size += 1
        return True

    def delete_front(self):
        if self.is_empty():
            return False
        self.head = (self.head + 1) % self.k
        self.size -= 1
        return True

    def delete_last(self):
        if self.is_empty():
            return False
        self.size -= 1
        return True

    def get_front(self):
        return -1 if self.is_empty() else self.slots[self.head]

    def get_rear(self):
        return -1 if self.is_empty() else self.slots[(self.head + self.size - 1) % self.k]

    def is_empty(self):
        return self.size == 0

    def is_full(self):
        return self.size == self.k
