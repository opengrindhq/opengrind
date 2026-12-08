from collections import deque


def minimum_moves(grid: list[list[int]]) -> int:
    n = len(grid)

    def free(r: int, c: int) -> bool:
        return 0 <= r < n and 0 <= c < n and grid[r][c] == 0

    # A position is (row, column, upright), where (row, column) is the snake's upper-left cell.
    start = (0, 0, False)
    goal = (n - 1, n - 2, False)
    moves = {start: 0}
    queue = deque([start])
    while queue:
        state = queue.popleft()
        if state == goal:
            return moves[state]
        r, c, upright = state
        if upright:
            options = []
            if free(r, c + 1) and free(r + 1, c + 1):
                options.append((r, c + 1, True))
            if free(r + 2, c):
                options.append((r + 1, c, True))
            if free(r, c + 1) and free(r + 1, c + 1):
                options.append((r, c, False))
        else:
            options = []
            if free(r, c + 2):
                options.append((r, c + 1, False))
            if free(r + 1, c) and free(r + 1, c + 1):
                options.append((r + 1, c, False))
                options.append((r, c, True))
        for nxt in options:
            if nxt not in moves:
                moves[nxt] = moves[state] + 1
                queue.append(nxt)
    return -1
