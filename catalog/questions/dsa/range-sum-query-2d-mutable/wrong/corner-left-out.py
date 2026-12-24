class NumMatrix:
    def __init__(self, matrix):
        self.matrix = [row[:] for row in matrix]
        self.prefix = self.build()

    def build(self):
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
        # Wrong on purpose: the corner above and to the left is taken away twice and never added back.
        p = self.prefix
        return p[row2 + 1][col2 + 1] - p[row1][col2 + 1] - p[row2 + 1][col1]
