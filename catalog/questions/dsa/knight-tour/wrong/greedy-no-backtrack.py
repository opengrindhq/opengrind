def knight_tour(n: int, m: int) -> list[list[int]]:
    # Wrong on purpose: always take the move with the fewest unused moves, and never undo a choice.
    moves = [(1, 2), (2, 1), (2, -1), (1, -2), (-1, -2), (-2, -1), (-2, 1), (-1, 2)]
    board = [[0] * m for _ in range(n)]
    board[0][0] = 1
    r, c = 0, 0
    for step in range(2, n * m + 1):
        best = None
        for dr, dc in moves:
            nr, nc = r + dr, c + dc
            if 0 <= nr < n and 0 <= nc < m and board[nr][nc] == 0:
                count = sum(1 for er, ec in moves
                            if 0 <= nr + er < n and 0 <= nc + ec < m and board[nr + er][nc + ec] == 0)
                key = (count, nr, nc)
                if best is None or key < best:
                    best = key
        if best is None:
            return [[-1] * m for _ in range(n)]
        _, r, c = best
        board[r][c] = step
    return board
