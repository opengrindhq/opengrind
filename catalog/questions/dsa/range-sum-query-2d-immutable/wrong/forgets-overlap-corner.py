class NumMatrix:
    def __init__(self, matrix, matrix_row_size, matrix_col_size):
        self.sums = [[0] * (matrix_col_size + 1) for _ in range(matrix_row_size + 1)]
        for r in range(matrix_row_size):
            for c in range(matrix_col_size):
                self.sums[r + 1][c + 1] = matrix[r][c] + self.sums[r][c + 1] + self.sums[r + 1][c] - self.sums[r][c]

    def sum_region(self, row1, col1, row2, col2):
        # Wrong on purpose: the shared top-left corner is taken away twice and never added back.
        s = self.sums
        return s[row2 + 1][col2 + 1] - s[row1][col2 + 1] - s[row2 + 1][col1]
