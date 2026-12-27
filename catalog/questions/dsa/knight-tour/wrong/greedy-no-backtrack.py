def knight_tour(n: int, m: int) -> list[list[int]]:
    # Wrong on purpose: always take the move with the fewest unused moves, and never undo a choice.
    moves = ((1, 2), (2, 1), (2, -1), (1, -2), (-1, -2), (-2, -1), (-2, 1), (-1, 2))
    board = [[0] * m for _ in range(n)]
    board[0][0] = 1
    r = c = 0
    for step in range(2, n * m + 1):
        # (unused squares one jump from (a, b), a, b) for every unused square (a, b) in reach; the smallest wins.
        best = min([(sum([0 <= a + dr < n and 0 <= b + dc < m and board[a + dr][b + dc] == 0 for dr, dc in moves]), a, b)
                    for a in range(n) for b in range(m)
                    if board[a][b] == 0 and (abs(a - r), abs(b - c)) in ((1, 2), (2, 1))], default=None)
        if best is None:
            stuck = board[r][c]
            break
        _, r, c = best
        board[r][c] = step
    else:
        return board
    return [[-1] * m for _ in range(n)]
