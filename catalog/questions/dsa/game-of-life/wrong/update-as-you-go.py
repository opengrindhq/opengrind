def game_of_life(board):
    # Wrong on purpose: each cell is changed at once, so later counts read cells that already changed.
    rows, cols = len(board), len(board[0])
    for r in range(rows):
        top, bottom = max(r - 1, 0), min(r + 1, rows - 1)
        for c in range(cols):
            left, right = max(c - 1, 0), min(c + 1, cols - 1)
            live = sum(board[rr][cc]
                       for rr in range(top, bottom + 1) for cc in range(left, right + 1)
                       if (rr, cc) != (r, c))
            alive = board[r][c]
            if live == 3 or (alive == 1 and live == 2):
                board[r][c] = 1
            else:
                board[r][c] = 0
