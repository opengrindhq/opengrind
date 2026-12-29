def max_collected_fruits(fruits: list) -> int:
    n = len(fruits)
    diagonal = 0
    for i in range(n):
        diagonal += fruits[i][i]
    above = _best_above_diagonal(fruits)
    transposed = [list(column) for column in zip(*fruits)]
    below = _best_above_diagonal(transposed)
    total = diagonal + above + below
    return total


def _best_above_diagonal(grid):
    # The best path from the top-right corner to the bottom-right corner through the rooms strictly above the diagonal.
    n = len(grid)
    unreachable = -1
    best = [unreachable] * n
    best[n - 1] = grid[0][n - 1]
    for row in range(1, n - 1):
        line = grid[row]
        current = [unreachable] * n
        for col in range(row + 1, n):
            reach = best[col - 1]
            if best[col] > reach:
                reach = best[col]
            if col + 1 < n and best[col + 1] > reach:
                reach = best[col + 1]
            collected = reach + line[col] if reach >= 0 else unreachable
            current[col] = collected
        best = current
    return best[n - 1]
