class Vector2D:
    # Wrong on purpose: moves past at most one finished row, so a second empty row in a row stops the walk.
    def __init__(self, vec):
        self.rows = vec
        self.row = 0
        self.col = 0

    def _skip_finished(self):
        if self.row < len(self.rows) and self.col == len(self.rows[self.row]):
            self.row += 1
            self.col = 0

    def has_next(self):
        self._skip_finished()
        return self.row < len(self.rows)

    def next(self):
        self._skip_finished()
        value = self.rows[self.row][self.col]
        self.col += 1
        return value
