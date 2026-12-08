def solve(board):
    # Wrong on purpose: searches from the top, left and right edges only, so a region touching just the bottom edge is captured.
    m, n = len(board), len(board[0])
    seeds = [(0, c) for c in range(n)] + [(r, 0) for r in range(m)] + [(r, n - 1) for r in range(m)]
    stack = [(r, c) for r, c in seeds if board[r][c] == "O"]
    safe = set()
    while stack:
        r, c = stack.pop()
        if (r, c) in safe:
            continue
        safe.add((r, c))
        for nr, nc in ((r + 1, c), (r - 1, c), (r, c + 1), (r, c - 1)):
            if 0 <= nr < m and 0 <= nc < n and board[nr][nc] == "O" and (nr, nc) not in safe:
                stack.append((nr, nc))
    for r in range(m):
        for c in range(n):
            if board[r][c] == "O" and (r, c) not in safe:
                board[r][c] = "X"
