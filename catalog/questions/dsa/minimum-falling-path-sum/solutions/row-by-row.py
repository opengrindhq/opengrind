def min_falling_path_sum(matrix: list[list[int]]) -> int:
    n = len(matrix)
    best = list(matrix[0])  # a path that ends in the top row is just that cell
    for i in range(1, n):
        above = best  # the smallest sums for the row above
        best = [0] * n
        for j in range(n):
            # The cells above that can step to column j, kept inside the grid.
            lo, hi = max(j - 1, 0), min(j + 1, n - 1)
            cheapest = min(above[lo:hi + 1])
            best[j] = matrix[i][j] + cheapest
    return min(best)
