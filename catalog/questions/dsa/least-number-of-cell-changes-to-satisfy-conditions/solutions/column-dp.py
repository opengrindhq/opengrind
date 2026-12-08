def minimum_operations(grid: list[list[int]]) -> int:
    rows, cols = len(grid), len(grid[0])
    counts = [[0] * 10 for _ in range(cols)]
    for row in grid:
        for j, value in enumerate(row):
            counts[j][value] += 1
    # best[v]: fewest changes for the columns so far, when the latest column is all v.
    best = [rows - counts[0][v] for v in range(10)]
    for j in range(1, cols):
        order = sorted(range(10), key=lambda v: best[v])
        cheapest, runner_up = order[0], order[1]
        best = [rows - counts[j][v] + best[runner_up if v == cheapest else cheapest] for v in range(10)]
    return min(best)
