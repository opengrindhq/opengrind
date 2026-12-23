def solve(board):
    m, n = len(board), len(board[0])
    cells = [(r, c) for r in range(m) for c in range(n) if board[r][c] == "O"]
    for r, c in cells:
        if board[r][c] != "O":
            continue  # Captured already, with an earlier cell of its region.
        # Search the region of this cell. Reaching the edge means it is not enclosed.
        seen = {(r, c)}
        stack = [(r, c)]
        touches_edge = False
        while stack:
            y, x = stack.pop()
            if y in (0, m - 1) or x in (0, n - 1):
                touches_edge = True
                break
            for ny, nx in ((y + 1, x), (y - 1, x), (y, x + 1), (y, x - 1)):
                if board[ny][nx] == "O" and (ny, nx) not in seen:
                    seen.add((ny, nx))
                    stack.append((ny, nx))
        if not touches_edge:
            for y, x in seen:
                board[y][x] = "X"
