def min_path_sum(grid: list[list[int]]) -> int:
    # Wrong on purpose: the route is fixed, along the top row and then down the last column.
    rows = len(grid)
    total = sum(grid[0])
    for r in range(1, rows):
        total += grid[r][-1]
    return total
