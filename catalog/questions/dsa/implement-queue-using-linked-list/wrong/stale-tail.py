class QNode:
    def __init__(self, val):
        self.val = val
        self.next = None


class MyQueue:
    def __init__(self):
        self.head = None
        self.tail = None

    def push(self, x):
        # Wrong on purpose: the back pointer is never cleared when the queue empties.
        node = QNode(x)
        if self.tail is None:
            self.head = node
            self.tail = node
        else:
            self.tail.next = node
            self.tail = node

    def pop(self):
        if self.head is None:
            return -1
        node = self.head
        self.head = node.next
        return node.val
