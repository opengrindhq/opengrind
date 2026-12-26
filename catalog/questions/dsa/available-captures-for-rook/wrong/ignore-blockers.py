def num_rook_captures(board: list[list[str]]) -> int:
    # Wrong on purpose: every pawn in the rook's row and column is counted, even behind another piece.
    r0, c0 = 0, 0
    for r in range(len(board)):
        for c in range(len(board[0])):
            if board[r][c] == "R":
                r0, c0 = r, c
    row = sum(1 for x in board[r0] if x == "p")
    col = sum(1 for row_cells in board if row_cells[c0] == "p")
    captures = row + col
    return captures
