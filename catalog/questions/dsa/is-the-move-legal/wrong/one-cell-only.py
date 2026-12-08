def check_move(board, r_move, c_move, color):
    # Wrong on purpose: looks only one cell away in each direction, then one more.
    other = "B" if color == "W" else "W"
    for dr in (-1, 0, 1):
        for dc in (-1, 0, 1):
            if dr == 0 and dc == 0:
                continue
            r, c = r_move + dr, c_move + dc
            if 0 <= r < 8 and 0 <= c < 8 and board[r][c] == other:
                r2, c2 = r + dr, c + dc
                if 0 <= r2 < 8 and 0 <= c2 < 8 and board[r2][c2] == color:
                    return True
    return False
