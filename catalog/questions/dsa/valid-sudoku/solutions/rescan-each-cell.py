def is_valid_sudoku(board):
    for r in range(9):
        for c in range(9):
            value = board[r][c]
            if value == ".":
                continue
            row_hits = [board[r][k] for k in range(9)].count(value)
            col_hits = [board[k][c] for k in range(9)].count(value)
            top, left = 3 * (r // 3), 3 * (c // 3)
            box_hits = [board[i][j] for i in range(top, top + 3) for j in range(left, left + 3)].count(value)
            if row_hits > 1 or col_hits > 1 or box_hits > 1:
                return False
    return True
