from collections import deque


def find_max_fish(grid: list[list[int]]) -> int:
    m = len(grid)
    n = len(grid[0])
    visited = [[False] * n for _ in range(m)]

    best = 0
    for r in range(m):
        for c in range(n):
            if grid[r][c] > 0 and not visited[r][c]:
                total = 0
                q = deque([(r, c)])
                visited[r][c] = True
                while q:
                    curr_r, curr_c = q.popleft()
                    total += grid[curr_r][curr_c]
                    for dr, dc in ((-1, 0), (1, 0), (0, -1), (0, 1)):
                        nr, nc = curr_r + dr, curr_c + dc
                        if 0 <= nr < m and 0 <= nc < n and grid[nr][nc] > 0 and not visited[nr][nc]:
                            visited[nr][nc] = True
                            q.append((nr, nc))
                best = max(best, total)
    return best
