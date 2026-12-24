class NumMatrix:
    def __init__(self, matrix):
        self.matrix = [row[:] for row in matrix]
        self.prefix = self.build()

    def build(self):
        # prefix[i][j] is the sum of every cell above row i and left of column j.
        m, n = len(self.matrix), len(self.matrix[0])
        prefix = [[0] * (n + 1) for _ in range(m + 1)]
        for i in range(m):
            for j in range(n):
                prefix[i + 1][j + 1] = self.matrix[i][j] + prefix[i][j + 1] + prefix[i + 1][j] - prefix[i][j]
        return prefix

    def update(self, row, col, val):
        self.matrix[row][col] = val
        self.prefix = self.build()

    def sum_region(self, row1, col1, row2, col2):
        answer = self.prefix[row2 + 1][col2 + 1]
        above = self.prefix[row1][col2 + 1]
        answer -= above
        left = self.prefix[row2 + 1][col1]
        answer -= left
        corner = self.prefix[row1][col1]  # above and left both held it, so it was taken away twice
        answer += corner
        return answer
