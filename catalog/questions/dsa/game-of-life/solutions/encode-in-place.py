def game_of_life(board):
    # The first bit keeps the old state; the second bit is the next state.
    rows, cols = len(board), len(board[0])
    for r in range(rows):
        top, bottom = max(r - 1, 0), min(r + 1, rows - 1)
        for c in range(cols):
            left, right = max(c - 1, 0), min(c + 1, cols - 1)
            live = sum(board[rr][cc] & 1
                       for rr in range(top, bottom + 1) for cc in range(left, right + 1)
                       if (rr, cc) != (r, c))
            alive = board[r][c] & 1
            next_alive = 1 if live == 3 or (alive == 1 and live == 2) else 0
            board[r][c] = both = alive + 2 * next_alive
    for r in range(rows):
        for c in range(cols):
            board[r][c] >>= 1  # drop the old state, keep the next
