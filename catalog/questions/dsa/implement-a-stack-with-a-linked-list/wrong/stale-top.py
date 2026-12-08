class LinkedStack:
    def __init__(self):
        self.head = None
        self.cached = -1
        self.count = 0

    def push(self, val):
        self.head = ListNode(val, self.head)
        self.cached = val
        self.count += 1

    def pop(self):
        if self.head is not None:
            self.head = self.head.next
            self.count -= 1

    def top(self):
        return self.cached

    def size(self):
        return self.count

    def is_empty(self):
        return self.head is None
