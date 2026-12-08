def game_of_life(board):
    # Wrong on purpose: a dead cell is born with three or more live neighbours, not exactly three.
    rows, cols = len(board), len(board[0])
    old = [row[:] for row in board]
    for r in range(rows):
        for c in range(cols):
            live = 0
            for dr in (-1, 0, 1):
                for dc in (-1, 0, 1):
                    if (dr or dc) and 0 <= r + dr < rows and 0 <= c + dc < cols:
                        live += old[r + dr][c + dc]
            if old[r][c]:
                board[r][c] = 1 if live in (2, 3) else 0
            else:
                board[r][c] = 1 if live >= 3 else 0
