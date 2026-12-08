class Cell:
    def __init__(self, val, nxt=None):
        self.val = val
        self.next = nxt


class MyLinkedList:
    def __init__(self):
        self.head = Cell(0)
        self.size = 0

    def get(self, index: int) -> int:
        if not 0 <= index < self.size:
            return -1
        node = self.head.next
        for _ in range(index):
            node = node.next
        return node.val

    def add_at_head(self, val: int) -> None:
        self.head.next = Cell(val, self.head.next)
        self.size += 1

    def add_at_tail(self, val: int) -> None:
        prev = self.head
        while prev.next is not None:
            prev = prev.next
        prev.next = Cell(val)
        self.size += 1

    def add_at_index(self, index: int, val: int) -> None:
        if index > self.size:
            return
        prev = self.head
        for _ in range(index):
            prev = prev.next
        prev.next = Cell(val, prev.next)
        self.size += 1

    def delete_at_index(self, index: int) -> None:
        if not 0 <= index < self.size:
            return
        prev = self.head
        for _ in range(index):
            prev = prev.next
        prev.next = prev.next.next
        self.size -= 1
