class QNode:
    def __init__(self, val):
        self.val = val
        self.next = None


class MyQueue:
    def __init__(self):
        self.head = None

    def push(self, x):
        node = QNode(x)
        if self.head is None:
            self.head = node
            return
        last = self.head
        while last.next is not None:
            last = last.next
        last.next = node

    def pop(self):
        if self.head is None:
            return -1
        node = self.head
        self.head = node.next
        return node.val
