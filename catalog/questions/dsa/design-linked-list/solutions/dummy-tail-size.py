class Cell:
    def __init__(self, val, nxt=None):
        self.val = val
        self.next = nxt


class MyLinkedList:
    def __init__(self):
        self.head = Cell(0)  # placeholder in front of the first value
        self.tail = self.head
        self.size = 0

    def get(self, index: int) -> int:
        if not 0 <= index < self.size:
            return -1
        node = self.head.next
        for _ in range(index):
            node = node.next
        return node.val

    def add_at_head(self, val: int) -> None:
        self.add_at_index(0, val)

    def add_at_tail(self, val: int) -> None:
        node = Cell(val)
        self.tail.next = node
        self.tail = node
        self.size += 1

    def add_at_index(self, index: int, val: int) -> None:
        if index > self.size:
            return
        if index == self.size:
            self.add_at_tail(val)
            return
        prev = self.head
        for _ in range(index):
            prev = prev.next
        added = Cell(val, prev.next)  # its own link first
        prev.next = added
        self.size += 1

    def delete_at_index(self, index: int) -> None:
        if not 0 <= index < self.size:
            return
        prev = self.head
        for _ in range(index):
            prev = prev.next
        gone = prev.next
        prev.next = gone.next
        if index == self.size - 1:
            self.tail = prev
        self.size -= 1
