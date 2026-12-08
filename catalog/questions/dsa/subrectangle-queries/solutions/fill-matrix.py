class SubrectangleQueries:
    def __init__(self, rectangle):
        self.grid = [row[:] for row in rectangle]

    def update_subrectangle(self, row1, col1, row2, col2, new_value):
        for r in range(row1, row2 + 1):
            for c in range(col1, col2 + 1):
                self.grid[r][c] = new_value

    def get_value(self, row, col):
        return self.grid[row][col]
