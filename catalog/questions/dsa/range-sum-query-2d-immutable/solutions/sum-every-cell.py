class NumMatrix:
    def __init__(self, matrix, matrix_row_size, matrix_col_size):
        self.matrix = matrix

    def sum_region(self, row1, col1, row2, col2):
        answer = 0
        for r in range(row1, row2 + 1):
            for c in range(col1, col2 + 1):
                answer += self.matrix[r][c]
        return answer
