class NumMatrix:
    def __init__(self, matrix):
        self.matrix = [row[:] for row in matrix]

    def update(self, row, col, val):
        self.matrix[row][col] = val

    def sum_region(self, row1, col1, row2, col2):
        total = 0
        for i in range(row1, row2 + 1):
            total += sum(self.matrix[i][col1:col2 + 1])
        return total
