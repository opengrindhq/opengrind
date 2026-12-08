def min_falling_path_sum(grid: list[list[int]]) -> int:
    above = [0] * len(grid)
    for row in grid:
        cheapest = min(above)
        above = [cell + cheapest for cell in row]
    return min(above)
