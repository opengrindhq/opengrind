def is_valid_chessboard(grid: list[list[int]]) -> bool:
    # Wrong on purpose: only the cells side by side are compared, never the cells above and below.
    for row in grid:
        for c in range(len(row) - 1):
            if row[c] == row[c + 1]:
                return False
    return True
