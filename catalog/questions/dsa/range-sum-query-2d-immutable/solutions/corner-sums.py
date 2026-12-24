class NumMatrix:
    def __init__(self, matrix, matrix_row_size, matrix_col_size):
        # sums[r][c] is the total of every cell above row r and left of column c; the zero border needs no special case.
        self.sums = [[0] * (matrix_col_size + 1) for _ in range(matrix_row_size + 1)]
        for r in range(matrix_row_size):
            for c in range(matrix_col_size):
                above = self.sums[r][c + 1]
                left = self.sums[r + 1][c]
                corner = self.sums[r][c]
                total = matrix[r][c] + above + left - corner
                self.sums[r + 1][c + 1] = total

    def sum_region(self, row1, col1, row2, col2):
        bottom, right = row2 + 1, col2 + 1
        answer = self.sums[bottom][right]
        above = self.sums[row1][right]
        answer -= above
        left = self.sums[bottom][col1]
        answer -= left
        corner = self.sums[row1][col1]  # above and left both held it, so it was taken away twice
        answer += corner
        return answer
