class NumMatrix:
    def __init__(self, matrix):
        self.m, self.n = len(matrix), len(matrix[0])
        self.values = [row[:] for row in matrix]
        # Starting totals over the whole prefix, so each tree cell is set in constant time.
        prefix = [[0] * (self.n + 1) for _ in range(self.m + 1)]
        for i in range(1, self.m + 1):
            for j in range(1, self.n + 1):
                prefix[i][j] = matrix[i - 1][j - 1] + prefix[i - 1][j] + prefix[i][j - 1] - prefix[i - 1][j - 1]
        self.tree = [[0] * (self.n + 1) for _ in range(self.m + 1)]
        for i in range(1, self.m + 1):
            for j in range(1, self.n + 1):
                li, lj = i - (i & -i), j - (j & -j)
                self.tree[i][j] = prefix[i][j] - prefix[li][j] - prefix[i][lj] + prefix[li][lj]

    def update(self, row, col, val):
        delta = val - self.values[row][col]
        self.values[row][col] = val
        i = row + 1
        while i <= self.m:
            j = col + 1
            while j <= self.n:
                self.tree[i][j] += delta
                j += j & -j
            i += i & -i

    def prefix_sum(self, row, col):
        # Sum of the cells with 1-based row at most row and column at most col.
        total = 0
        i = row
        while i > 0:
            j = col
            while j > 0:
                total += self.tree[i][j]
                j -= j & -j
            i -= i & -i
        return total

    def sum_region(self, row1, col1, row2, col2):
        return (self.prefix_sum(row2 + 1, col2 + 1) - self.prefix_sum(row1, col2 + 1)
                - self.prefix_sum(row2 + 1, col1) + self.prefix_sum(row1, col1))
