def min_falling_path_sum(grid: list[list[int]]) -> int:
    n = len(grid)
    # From the row above: its smallest sum, that sum's column, and the smallest sum in any other column.
    best, best_col, runner_up = 0, -1, 0
    for r, row in enumerate(grid):
        sums = [row[j] + (runner_up if j == best_col else best) for j in range(n)]
        best_col = min(range(n), key=lambda j: sums[j])
        best = sums[best_col]
        # A one-cell grid has no other column. Its only row has no row below to need one.
        runner_col = min((j for j in range(n) if j != best_col), key=lambda j: sums[j], default=best_col)
        runner_up = sums[runner_col]
    return best
