class LinkedStack:
    def __init__(self):
        self.head = None
        self.count = 0

    def push(self, val):
        self.head = ListNode(val, self.head)
        self.count += 1

    def pop(self):
        if self.head is not None:
            self.head = self.head.next
            self.count -= 1

    def top(self):
        return -1 if self.head is None else self.head.val

    def size(self):
        return self.count

    def is_empty(self):
        return self.head is None
