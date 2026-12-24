class NumMatrix:
    def __init__(self, matrix):
        self.values = [row[:] for row in matrix]
        prefix = [[0] * (len(matrix[0]) + 1) for _ in range(len(matrix) + 1)]
        for i in range(len(matrix)):
            for j in range(len(matrix[0])):
                prefix[i + 1][j + 1] = matrix[i][j] + prefix[i][j + 1] + prefix[i + 1][j] - prefix[i][j]
        self.prefix = prefix

    def update(self, row, col, val):
        delta = val - self.values[row][col]
        self.values[row][col] = val
        # Wrong on purpose: only the one total at this cell is corrected, not every total the cell feeds.
        self.prefix[row + 1][col + 1] += delta

    def sum_region(self, row1, col1, row2, col2):
        p = self.prefix
        return p[row2 + 1][col2 + 1] - p[row1][col2 + 1] - p[row2 + 1][col1] + p[row1][col1]
