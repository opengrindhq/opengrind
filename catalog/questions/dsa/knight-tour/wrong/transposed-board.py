def knight_tour(n: int, m: int) -> list[list[int]]:
    # Wrong on purpose: the board is built with its rows and columns swapped.
    moves = [(1, 2), (2, 1), (2, -1), (1, -2), (-1, -2), (-2, -1), (-2, 1), (-1, 2)]
    rows, cols = m, n
    board = [[0] * cols for _ in range(rows)]
    board[0][0] = 1
    r, c = 0, 0
    for step in range(2, rows * cols + 1):
        best = None
        for dr, dc in moves:
            nr, nc = r + dr, c + dc
            if 0 <= nr < rows and 0 <= nc < cols and board[nr][nc] == 0:
                count = sum(1 for er, ec in moves
                            if 0 <= nr + er < rows and 0 <= nc + ec < cols and board[nr + er][nc + ec] == 0)
                key = (count, nr, nc)
                if best is None or key < best:
                    best = key
        if best is None:
            return [[-1] * cols for _ in range(rows)]
        _, r, c = best
        board[r][c] = step
    return board
