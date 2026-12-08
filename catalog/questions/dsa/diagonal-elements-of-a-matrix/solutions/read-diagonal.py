def diagonal_elements(grid: list[list[int]]) -> list[int]:
    size = min(len(grid), len(grid[0]))
    return [grid[i][i] for i in range(size)]
