def count_negatives(grid: list[list[int]]) -> int:
    return sum(1 for row in grid if any(value < 0 for value in row))
