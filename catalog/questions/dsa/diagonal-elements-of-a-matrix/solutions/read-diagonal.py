def diagonal_elements(grid: list[list[int]]) -> list[int]:
    rows = len(grid)
    cols = len(grid[0])
    size = min(rows, cols)
    out = []
    for i in range(size):
        out.append(grid[i][i])
    return out
