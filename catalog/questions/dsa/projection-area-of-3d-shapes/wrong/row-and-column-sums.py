def projection_area(grid: list[list[int]]) -> int:
    # Wrong on purpose: the front and side shadows add up every tower in a row or column.
    n = len(grid)
    top = sum(1 for row in grid for height in row if height > 0)
    front = sum(sum(row) for row in grid)
    side = sum(sum(grid[i][j] for i in range(n)) for j in range(n))
    return top + front + side
