from collections import deque


def min_path_cost(grid: list[list[int]]) -> int:
    # Wrong on purpose: a plain breadth-first walk that fixes each cell's total on first reach.
    rows, cols = len(grid), len(grid[0])
    best = [[None] * cols for _ in range(rows)]
    best[0][0] = grid[0][0]
    queue = deque([(0, 0)])
    while queue:
        r, c = queue.popleft()
        for nr, nc in ((r, c + 1), (r + 1, c), (r, c - 1), (r - 1, c)):
            if 0 <= nr < rows and 0 <= nc < cols and best[nr][nc] is None:
                best[nr][nc] = best[r][c] + grid[nr][nc]
                queue.append((nr, nc))
    return best[rows - 1][cols - 1]
