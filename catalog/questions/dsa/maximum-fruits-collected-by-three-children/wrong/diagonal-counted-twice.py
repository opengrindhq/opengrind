def max_collected_fruits(fruits: list) -> int:
    # Wrong on purpose: the other two children may also enter the diagonal rooms the first child has emptied.
    n = len(fruits)
    diagonal = 0
    for i in range(n):
        diagonal += fruits[i][i]
    above = _best_with_diagonal(fruits)
    transposed = [list(column) for column in zip(*fruits)]
    below = _best_with_diagonal(transposed)
    total = diagonal + above + below
    return total


def _best_with_diagonal(grid):
    n = len(grid)
    unreachable = -1
    best = [unreachable] * n
    best[n - 1] = grid[0][n - 1]
    for row in range(1, n - 1):
        line = grid[row]
        current = [unreachable] * n
        for col in range(row, n):
            reach = best[col - 1] if col > 0 else unreachable
            if best[col] > reach:
                reach = best[col]
            if col + 1 < n and best[col + 1] > reach:
                reach = best[col + 1]
            collected = reach + line[col] if reach >= 0 else unreachable
            current[col] = collected
        best = current
    return max(best)
