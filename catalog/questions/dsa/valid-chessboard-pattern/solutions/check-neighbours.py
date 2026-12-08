def is_valid_chessboard(grid: list[list[int]]) -> bool:
    rows = len(grid)
    cols = len(grid[0])
    for r in range(rows):
        for c in range(cols):
            if c + 1 < cols and grid[r][c] == grid[r][c + 1]:
                return False
            if r + 1 < rows and grid[r][c] == grid[r + 1][c]:
                return False
    return True
