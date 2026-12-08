def is_valid_sudoku(board):
    # Wrong on purpose: empty cells are counted as a digit, so two of them in one unit look like a repeat.
    units = [[board[r][c] for c in range(9)] for r in range(9)]
    units += [[board[r][c] for r in range(9)] for c in range(9)]
    units += [[board[r][c] for r in range(top, top + 3) for c in range(left, left + 3)]
              for top in (0, 3, 6) for left in (0, 3, 6)]
    return all(len(set(unit)) == 9 for unit in units)
