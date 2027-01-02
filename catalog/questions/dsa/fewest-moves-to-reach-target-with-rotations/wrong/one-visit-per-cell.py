from collections import deque


def minimum_moves(grid: list[list[int]]) -> int:
    # Wrong on purpose: a cell is marked as visited without saying whether the snake lay flat or stood.
    n = len(grid)

    def free(r: int, c: int) -> bool:
        return 0 <= r < n and 0 <= c < n and grid[r][c] == 0

    visited = {(0, 0)}
    queue = deque([(0, 0, 0, 0)])
    while queue:
        r, c, up, count = queue.popleft()
        if r == n - 1 and c == n - 2 and up == 0:
            return count
        options = []
        if up == 1:
            if free(r, c + 1) and free(r + 1, c + 1):
                options.append((r, c + 1, 1))
                options.append((r, c, 0))
            if free(r + 2, c):
                options.append((r + 1, c, 1))
        else:
            if free(r, c + 2):
                options.append((r, c + 1, 0))
            if free(r + 1, c) and free(r + 1, c + 1):
                options.append((r + 1, c, 0))
                options.append((r, c, 1))
        for nr, nc, nup in options:
            if (nr, nc) not in visited:
                visited.add((nr, nc))
                queue.append((nr, nc, nup, count + 1))
    return -1
