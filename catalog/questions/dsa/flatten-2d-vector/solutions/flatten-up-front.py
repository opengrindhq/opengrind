class Vector2D:
    # Not the optimal answer: every value is copied into one list first, which costs extra space.
    def __init__(self, vec: list[list[int]]):
        self.values = [x for row in vec for x in row]
        self.pos = 0

    def next(self) -> int:
        self.pos += 1
        return self.values[self.pos - 1]

    def has_next(self) -> bool:
        return self.pos < len(self.values)
