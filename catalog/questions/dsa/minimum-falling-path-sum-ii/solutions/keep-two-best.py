def min_falling_path_sum(grid: list[list[int]]) -> int:
    # Sums for the row above: the cheapest one, its column, and the cheapest one in any other column.
    best, best_col, runner_up = 0, -1, 0
    for row in grid:
        costs = [row[j] + (runner_up if j == best_col else best) for j in range(len(row))]
        best_col = min(range(len(row)), key=lambda j: costs[j])
        best = costs[best_col]
        runner_up = min((costs[j] for j in range(len(row)) if j != best_col), default=0)
    return best
