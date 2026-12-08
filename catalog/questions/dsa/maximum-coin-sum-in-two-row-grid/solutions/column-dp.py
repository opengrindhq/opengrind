def max_coins(grid: list[list[int]]) -> int:
    free, busy = 0, 0
    for top, bottom in zip(grid[0], grid[1]):
        free, busy = max(free, busy), free + max(top, bottom)
    return max(free, busy)
