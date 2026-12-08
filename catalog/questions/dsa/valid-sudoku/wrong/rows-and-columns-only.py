def is_valid_sudoku(board):
    # Wrong on purpose: the 3 by 3 boxes are never checked.
    for r in range(9):
        seen = [board[r][c] for c in range(9) if board[r][c] != "."]
        if len(seen) != len(set(seen)):
            return False
    for c in range(9):
        seen = [board[r][c] for r in range(9) if board[r][c] != "."]
        if len(seen) != len(set(seen)):
            return False
    return True
