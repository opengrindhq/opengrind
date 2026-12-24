class Vector2D:
    # Not the optimal answer: every value is copied into one list first, which costs extra space.
    def __init__(self, vec: list[list[int]]):
        self.values = []
        for row in vec:
            for value in row:
                self.values.append(value)
        self.pos = 0

    def next(self) -> int:
        value = self.values[self.pos]
        self.pos += 1
        return value

    def has_next(self) -> bool:
        return self.pos < len(self.values)
