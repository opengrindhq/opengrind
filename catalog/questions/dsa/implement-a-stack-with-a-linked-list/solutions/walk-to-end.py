class LinkedStack:
    def __init__(self):
        self.head = None

    def push(self, val):
        node = ListNode(val, None)
        if self.head is None:
            self.head = node
            return
        last = self.head
        while last.next is not None:
            last = last.next
        last.next = node

    def pop(self):
        if self.head is None:
            return
        if self.head.next is None:
            self.head = None
            return
        before = self.head
        while before.next.next is not None:
            before = before.next
        before.next = None

    def top(self):
        if self.head is None:
            return -1
        last = self.head
        while last.next is not None:
            last = last.next
        return last.val

    def size(self):
        count = 0
        node = self.head
        while node is not None:
            count += 1
            node = node.next
        return count

    def is_empty(self):
        return self.head is None
