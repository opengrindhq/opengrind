class Vector2D:
    def __init__(self, vec: list[list[int]]):
        self.rows = vec
        self.row = 0
        self.col = 0

    def _skip_finished(self) -> None:
        # Move past rows with no values left, empty rows included.
        while self.row < len(self.rows) and self.col == len(self.rows[self.row]):
            self.row += 1
            self.col = 0

    def has_next(self) -> bool:
        self._skip_finished()
        return self.row < len(self.rows)

    def next(self) -> int:
        self._skip_finished()
        current = self.rows[self.row]
        value = current[self.col]
        self.col += 1
        return value
