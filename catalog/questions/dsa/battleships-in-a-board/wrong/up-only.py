def count_battleships(board):
    # Wrong on purpose: counts every ship cell that has no ship cell above it.
    count = 0
    for r, row in enumerate(board):
        for c, cell in enumerate(row):
            if cell == "X" and (r == 0 or board[r - 1][c] != "X"):
                count += 1
    return count
