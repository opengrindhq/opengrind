def check_move(board, r_move, c_move, color):
    other = "B" if color == "W" else "W"
    ends = []
    for r in range(8):
        for c in range(8):
            if board[r][c] == color:
                ends.append((r, c))
    for r_end, c_end in ends:
        down, across = r_end - r_move, c_end - c_move
        far = max(abs(down), abs(across))
        straight = down == 0 or across == 0 or abs(down) == abs(across)
        if not straight or far < 2:
            continue
        dr, dc = down // far, across // far
        gap, filled = far - 1, 0
        for k in range(1, far):
            r, c = r_move + k * dr, c_move + k * dc
            if board[r][c] == other:
                filled += 1
        if filled == gap:
            return True
    return False
