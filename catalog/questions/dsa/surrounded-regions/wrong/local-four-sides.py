def solve(board):
    # Wrong on purpose: flips an O only when all four of its neighbours are X, so a pair of O cells is missed.
    m, n = len(board), len(board[0])
    flips = []
    for r in range(1, m - 1):
        for c in range(1, n - 1):
            if board[r][c] == "O" and board[r - 1][c] == board[r + 1][c] == board[r][c - 1] == board[r][c + 1] == "X":
                flips.append((r, c))
    for r, c in flips:
        board[r][c] = "X"
