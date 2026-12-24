class MyCircularDeque:
    def __init__(self, k):
        self.k = k
        self.slots = [0] * k
        self.head = 0  # slot of the front item
        self.size = 0

    def insert_front(self, value):
        if self.is_full():
            return False
        front = (self.head - 1 + self.k) % self.k  # one slot back, wrapped before the start
        self.slots[front] = value
        self.head = front
        self.size += 1
        return True

    def insert_last(self, value):
        if self.is_full():
            return False
        slot = (self.head + self.size) % self.k  # just after the last item, wrapped past the end
        self.slots[slot] = value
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
        if self.is_empty():
            return -1
        back = (self.head + self.size - 1) % self.k
        return self.slots[back]

    def is_empty(self):
        return self.size == 0

    def is_full(self):
        return self.size == self.k
