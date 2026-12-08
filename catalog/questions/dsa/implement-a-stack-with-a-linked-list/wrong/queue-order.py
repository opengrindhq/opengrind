class LinkedStack:
    def __init__(self):
        self.head = None
        self.tail = None
        self.count = 0

    def push(self, val):
        node = ListNode(val, None)
        if self.tail is None:
            self.head = self.tail = node
        else:
            self.tail.next = node
            self.tail = node
        self.count += 1

    def pop(self):
        if self.head is None:
            return
        self.head = self.head.next
        if self.head is None:
            self.tail = None
        self.count -= 1

    def top(self):
        return -1 if self.head is None else self.head.val

    def size(self):
        return self.count

    def is_empty(self):
        return self.head is None
