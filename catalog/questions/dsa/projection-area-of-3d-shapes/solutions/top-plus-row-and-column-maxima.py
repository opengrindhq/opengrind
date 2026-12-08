def projection_area(grid: list[list[int]]) -> int:
    top = sum(1 for row in grid for height in row if height > 0)
    front = sum(max(row) for row in grid)
    side = sum(max(column) for column in zip(*grid))
    return top + front + side
