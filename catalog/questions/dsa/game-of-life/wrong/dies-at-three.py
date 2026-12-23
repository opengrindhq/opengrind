def game_of_life(board):
    # Wrong on purpose: a live cell with exactly three live neighbours dies, as if it were overcrowded.
    rows, cols = len(board), len(board[0])
    old = [row[:] for row in board]
    for r in range(rows):
        top, bottom = max(r - 1, 0), min(r + 1, rows - 1)
        for c in range(cols):
            left, right = max(c - 1, 0), min(c + 1, cols - 1)
            live = sum(old[rr][cc]
                       for rr in range(top, bottom + 1) for cc in range(left, right + 1)
                       if (rr, cc) != (r, c))
            if old[r][c]:
                board[r][c] = 1 if live == 2 else 0
            else:
                board[r][c] = 1 if live == 3 else 0
