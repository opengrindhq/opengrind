def game_of_life(board):
    rows, cols = len(board), len(board[0])
    # Bit 0 holds the old state; bit 1 is set where the cell is alive next.
    for r in range(rows):
        for c in range(cols):
            live = 0
            for dr in (-1, 0, 1):
                for dc in (-1, 0, 1):
                    if (dr or dc) and 0 <= r + dr < rows and 0 <= c + dc < cols:
                        live += board[r + dr][c + dc] & 1
            alive = board[r][c] & 1
            if live == 3 or (alive and live == 2):
                board[r][c] |= 2
    for r in range(rows):
        for c in range(cols):
            board[r][c] >>= 1
