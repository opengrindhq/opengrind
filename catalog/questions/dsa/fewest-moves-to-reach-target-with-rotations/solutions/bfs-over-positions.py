from collections import deque


def minimum_moves(grid: list[list[int]]) -> int:
    n = len(grid)
    empty = {(r, c) for r in range(n) for c in range(n) if grid[r][c] == 0}

    # A position is the snake's upper-left cell (r, c), and up: 0 when it lies flat, 1 when it stands.
    # moves[up][r][c] is the number of moves to reach that position, or None if it is not reached yet.
    moves = [[[None] * n for _ in range(n)] for _ in range(2)]
    moves[0][0][0] = 0
    queue = deque([(0, 0, 0)])
    while queue:
        r, c, up = queue.popleft()
        count = moves[up][r][c]
        if r == n - 1 and c == n - 2 and up == 0:
            return count
        options = []
        if up == 1:
            if (r, c + 1) in empty and (r + 1, c + 1) in empty:
                options.append((r, c + 1, 1))  # slide right
                options.append((r, c, 0))  # turn flat
            if (r + 2, c) in empty:
                options.append((r + 1, c, 1))  # slide down
        else:
            if (r, c + 2) in empty:
                options.append((r, c + 1, 0))  # slide right
            if (r + 1, c) in empty and (r + 1, c + 1) in empty:
                options.append((r + 1, c, 0))  # slide down
                options.append((r, c, 1))  # turn upright
        for nr, nc, nup in options:
            if moves[nup][nr][nc] is None:
                moves[nup][nr][nc] = count + 1
                queue.append((nr, nc, nup))
    return -1
