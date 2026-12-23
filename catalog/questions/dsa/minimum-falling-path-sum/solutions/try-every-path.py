def min_falling_path_sum(matrix: list[list[int]]) -> int:
    n = len(matrix)

    def cheapest_from(row: int, col: int) -> int:
        # The smallest sum of a path from this cell to the bottom row.
        value = matrix[row][col]
        if row == n - 1:
            return value
        cheapest = float("inf")
        for next_col in range(max(col - 1, 0), min(col + 1, n - 1) + 1):
            below = cheapest_from(row + 1, next_col)
            cheapest = min(cheapest, below)
        return value + cheapest

    best = float("inf")
    for top in range(n):
        total = cheapest_from(0, top)
        best = min(best, total)
    return best
