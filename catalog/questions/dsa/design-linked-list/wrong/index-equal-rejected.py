class MyLinkedList:
    # Wrong on purpose: refuses to insert at the end, when index equals the length.
    def __init__(self):
        self.items = []

    def get(self, index: int) -> int:
        return self.items[index] if 0 <= index < len(self.items) else -1

    def add_at_head(self, val: int) -> None:
        self.items.insert(0, val)

    def add_at_tail(self, val: int) -> None:
        self.items.append(val)

    def add_at_index(self, index: int, val: int) -> None:
        if index >= len(self.items):
            return
        self.items.insert(index, val)

    def delete_at_index(self, index: int) -> None:
        if 0 <= index < len(self.items):
            del self.items[index]
