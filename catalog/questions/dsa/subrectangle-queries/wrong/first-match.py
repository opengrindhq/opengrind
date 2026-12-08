class SubrectangleQueries:
    def __init__(self, rectangle):
        self.start = [row[:] for row in rectangle]
        self.updates = []

    def update_subrectangle(self, row1, col1, row2, col2, new_value):
        self.updates.append((row1, col1, row2, col2, new_value))

    def get_value(self, row, col):
        # Wrong on purpose: scans from the oldest update, so an overwritten value wins.
        for r1, c1, r2, c2, value in self.updates:
            if r1 <= row <= r2 and c1 <= col <= c2:
                return value
        return self.start[row][col]
