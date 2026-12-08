def num_rook_captures(board: list[list[str]]) -> int:
    # Wrong on purpose: the first piece in each direction is counted, bishop or pawn.
    rows, cols = len(board), len(board[0])
    r0, c0 = next((r, c) for r in range(rows) for c in range(cols) if board[r][c] == "R")
    captures = 0
    for dr, dc in ((1, 0), (-1, 0), (0, 1), (0, -1)):
        r, c = r0 + dr, c0 + dc
        while 0 <= r < rows and 0 <= c < cols:
            if board[r][c] != ".":
                captures += 1
                break
            r += dr
            c += dc
    return captures
