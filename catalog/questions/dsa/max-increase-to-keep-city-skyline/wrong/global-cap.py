def max_increase_keeping_skyline(grid: list[list[int]]) -> int:
    # Wrong on purpose: every building is capped at the tallest building in the whole city.
    tallest = max(max(row) for row in grid)
    return sum(tallest - height for row in grid for height in row)
