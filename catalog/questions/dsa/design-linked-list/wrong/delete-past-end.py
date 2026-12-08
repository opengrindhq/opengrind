class MyLinkedList:
    # Wrong on purpose: the delete bound is off by one, so an index equal to the length gets through.
    def __init__(self):
        self.items = []

    def get(self, index: int) -> int:
        return self.items[index] if 0 <= index < len(self.items) else -1

    def add_at_head(self, val: int) -> None:
        self.items.insert(0, val)

    def add_at_tail(self, val: int) -> None:
        self.items.append(val)

    def add_at_index(self, index: int, val: int) -> None:
        if 0 <= index <= len(self.items):
            self.items.insert(index, val)

    def delete_at_index(self, index: int) -> None:
        if index > len(self.items):
            return
        del self.items[index]
