class Vector2D:
    # Wrong on purpose: has_next looks only at the current row, so an empty row hides the rest.
    def __init__(self, vec):
        self.rows = vec
        self.row = 0
        self.col = 0

    def has_next(self):
        return self.row < len(self.rows) and self.col < len(self.rows[self.row])

    def next(self):
        value = self.rows[self.row][self.col]
        self.col += 1
        if self.row < len(self.rows) and self.col == len(self.rows[self.row]):
            self.row += 1
            self.col = 0
        return value
