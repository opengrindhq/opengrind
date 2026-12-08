from collections import deque


def contains_cycle(grid: list[list[str]]) -> bool:
    rows, cols = len(grid), len(grid[0])
    seen = [[False] * cols for _ in range(rows)]
    for r in range(rows):
        for c in range(cols):
            if seen[r][c]:
                continue
            seen[r][c] = True
            queue = deque([(r, c, -1, -1)])  # cell, then the cell it was reached from
            while queue:
                x, y, px, py = queue.popleft()
                for nx, ny in ((x + 1, y), (x - 1, y), (x, y + 1), (x, y - 1)):
                    if not (0 <= nx < rows and 0 <= ny < cols) or grid[nx][ny] != grid[x][y]:
                        continue
                    if (nx, ny) == (px, py):
                        continue
                    if seen[nx][ny]:
                        return True
                    seen[nx][ny] = True
                    queue.append((nx, ny, x, y))
    return False
