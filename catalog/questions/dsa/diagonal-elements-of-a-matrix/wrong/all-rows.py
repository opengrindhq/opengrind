def diagonal_elements(grid: list[list[int]]) -> list[int]:
    # Wrong on purpose: loops over every row, so it runs past the last column of a tall grid.
    return [grid[i][i] for i in range(len(grid))]
