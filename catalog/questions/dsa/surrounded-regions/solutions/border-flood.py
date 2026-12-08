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
        r, c = stack.pop()
        for nr, nc in ((r + 1, c), (r - 1, c), (r, c + 1), (r, c - 1)):
            if 0 <= nr < m and 0 <= nc < n and board[nr][nc] == "O":
                board[nr][nc] = "#"
                stack.append((nr, nc))
    # Unmarked O cells are enclosed; marked ones touch the edge and go back to O.
    for r in range(m):
        for c in range(n):
            if board[r][c] == "O":
                board[r][c] = "X"
            elif board[r][c] == "#":
                board[r][c] = "O"
