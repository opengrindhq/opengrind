def solve(board):
    m, n = len(board), len(board[0])
    # Mark, with a temporary symbol, every O that can reach the edge.
    stack = []
    for r in range(m):
        for c in range(n):
            if (r in (0, m - 1) or c in (0, n - 1)) and board[r][c] == "O":
                board[r][c] = "#"
                stack.append((r, c))
    while stack:
        y, x = stack.pop()
        # An O on one of its four sides with no mark yet can reach the edge through this cell.
        joined = [
            (ny, nx)
            for ny, nx in ((y + 1, x), (y - 1, x), (y, x + 1), (y, x - 1))
            if 0 <= ny < m and 0 <= nx < n and board[ny][nx] == "O"
        ]
        for ny, nx in joined:
            board[ny][nx] = "#"
        stack.extend(joined)
    # Unmarked O cells are enclosed; marked ones can reach the edge and go back to O.
    for r in range(m):
        for c in range(n):
            if board[r][c] == "O":
                board[r][c] = "X"
            elif board[r][c] == "#":
                board[r][c] = "O"
