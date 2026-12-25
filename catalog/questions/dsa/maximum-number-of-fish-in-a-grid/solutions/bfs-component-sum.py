from collections import deque


def find_max_fish(grid: list[list[int]]) -> int:
    m, n = len(grid), len(grid[0])
    visited = [[False] * n for _ in range(m)]
    best = 0
    for r in range(m):
        for c in range(n):
            fresh = grid[r][c] > 0 and not visited[r][c]  # water that no walk has reached yet
            if not fresh:
                continue
            visited[r][c] = True
            waiting = deque([(r, c)])
            total = 0
            while waiting:
                y, x = waiting.popleft()
                total += grid[y][x]
                for dr, dc in ((-1, 0), (1, 0), (0, -1), (0, 1)):
                    ny, nx = y + dr, x + dc
                    if 0 <= ny < m and 0 <= nx < n and grid[ny][nx] > 0 and not visited[ny][nx]:
                        visited[ny][nx] = True
                        waiting.append((ny, nx))
            best = max(best, total)
    return best
