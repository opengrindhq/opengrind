class NumMatrix:
    def __init__(self, matrix):
        m, n = len(matrix), len(matrix[0])
        self.values = [row[:] for row in matrix]
        self.prefix = [[0] * (n + 1) for _ in range(m + 1)]
        for i in range(m):
            for j in range(n):
                self.prefix[i + 1][j + 1] = (matrix[i][j] + self.prefix[i][j + 1]
                                             + self.prefix[i + 1][j] - self.prefix[i][j])

    def update(self, row, col, val):
        delta = val - self.values[row][col]
        self.values[row][col] = val
        # Wrong on purpose: only the one total at this cell is corrected, not every total the cell feeds.
        self.prefix[row + 1][col + 1] += delta

    def sum_region(self, row1, col1, row2, col2):
        p = self.prefix
        return p[row2 + 1][col2 + 1] - p[row1][col2 + 1] - p[row2 + 1][col1] + p[row1][col1]
