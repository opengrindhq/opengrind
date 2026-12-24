class NumMatrix:
    def __init__(self, matrix):
        self.m, self.n = len(matrix), len(matrix[0])
        self.values = [row[:] for row in matrix]
        # Totals from the top left corner, used once, so each block's sum is set in constant time.
        prefix = [[0] * (self.n + 1) for _ in range(self.m + 1)]
        for i in range(1, self.m + 1):
            for j in range(1, self.n + 1):
                prefix[i][j] = matrix[i - 1][j - 1] + prefix[i - 1][j] + prefix[i][j - 1] - prefix[i - 1][j - 1]
        # Block (i, j) ends at row i and column j, counted from 1. It is height rows tall, and
        # it starts just after column left.
        lefts = [j - (j & -j) for j in range(self.n + 1)]
        self.tree = [[0] * (self.n + 1)]
        for i in range(1, self.m + 1):
            height = i & -i
            above = prefix[i - height]
            sums = [prefix[i][j] - above[j] - prefix[i][left] + above[left] for j, left in enumerate(lefts)]
            self.tree.append(sums)

    def update(self, row, col, val):
        delta = val - self.values[row][col]
        self.values[row][col] = val
        i = row + 1
        while i <= self.m:
            height = i & -i
            j = col + 1
            while j <= self.n:
                self.tree[i][j] += delta
                width = j & -j
                j += width
            i += height

    def prefix_sum(self, rows, cols):
        # Sum of the first `rows` rows, in the first `cols` columns.
        total, i = 0, rows
        while i > 0:
            height = i & -i
            j = cols
            while j > 0:
                total += self.tree[i][j]
                width = j & -j
                j -= width
            i -= height
        return total

    def sum_region(self, row1, col1, row2, col2):
        whole = self.prefix_sum(row2 + 1, col2 + 1)
        above = self.prefix_sum(row1, col2 + 1)
        left = self.prefix_sum(row2 + 1, col1)
        corner = self.prefix_sum(row1, col1)
        return whole - above - left + corner
