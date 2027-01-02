def minimum_operations(grid: list[list[int]]) -> int:
    rows, cols = len(grid), len(grid[0])
    # changes[j][v]: how many cells of column j must change to make it all v.
    changes = [[rows] * 10 for _ in range(cols)]
    for row in grid:
        for col, value in enumerate(row):
            changes[col][value] -= 1
    # best[v]: fewest changes for the columns so far, when the latest column is all v.
    best = changes[0]
    for j in range(1, cols):
        order = sorted(range(10), key=lambda v: best[v])
        cheapest, runner_up = order[0], order[1]
        best = [changes[j][v] + best[runner_up if v == cheapest else cheapest] for v in range(10)]
    last = best.index(min(best))
    return best[last]
