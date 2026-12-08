class MyCircularDeque:
    def __init__(self, k):
        self.k = k
        self.items = []  # front first

    def insert_front(self, value):
        if len(self.items) == self.k:
            return False
        self.items.insert(0, value)
        return True

    def insert_last(self, value):
        if len(self.items) == self.k:
            return False
        self.items.append(value)
        return True

    def delete_front(self):
        if not self.items:
            return False
        self.items.pop(0)
        return True

    def delete_last(self):
        if not self.items:
            return False
        self.items.pop()
        return True

    def get_front(self):
        return self.items[0] if self.items else -1

    def get_rear(self):
        return self.items[-1] if self.items else -1

    def is_empty(self):
        return not self.items

    def is_full(self):
        return len(self.items) == self.k
