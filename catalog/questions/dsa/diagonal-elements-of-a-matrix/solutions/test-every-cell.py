def diagonal_elements(grid: list[list[int]]) -> list[int]:
    rows = len(grid)
    cols = len(grid[0])
    out = []
    for r in range(rows):
        for c in range(cols):
            if r == c:
                out.append(grid[r][c])
    return out
