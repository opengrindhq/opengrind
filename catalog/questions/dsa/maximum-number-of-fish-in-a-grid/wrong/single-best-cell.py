def find_max_fish(grid: list[list[int]]) -> int:
    best = 0
    for row in grid:
        for val in row:
            best = max(best, val)
    return best
