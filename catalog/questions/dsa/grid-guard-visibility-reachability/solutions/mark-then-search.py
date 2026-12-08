from collections import deque


def can_reach(grid: list[list[int]], target_row: int, target_col: int) -> bool:
    n, m = len(grid), len(grid[0])
    seen = [[False] * m for _ in range(n)]
    # Each guard walks outward in four directions until something stops its sight.
    for r in range(n):
        for c in range(m):
            if grid[r][c] != 2:
                continue
            for dr, dc in ((1, 0), (-1, 0), (0, 1), (0, -1)):
                rr, cc = r + dr, c + dc
                while 0 <= rr < n and 0 <= cc < m and grid[rr][cc] == 0:
                    seen[rr][cc] = True
                    rr += dr
                    cc += dc

    def safe(r: int, c: int) -> bool:
        return grid[r][c] == 0 and not seen[r][c]

    if not safe(target_row, target_col):
        return False
    visited = [[False] * m for _ in range(n)]
    queue = deque()
    for r, c in ((0, 0), (0, m - 1), (n - 1, 0), (n - 1, m - 1)):
        if safe(r, c) and not visited[r][c]:
            visited[r][c] = True
            queue.append((r, c))
    while queue:
        r, c = queue.popleft()
        if r == target_row and c == target_col:
            return True
        for dr, dc in ((1, 0), (-1, 0), (0, 1), (0, -1)):
            nr, nc = r + dr, c + dc
            if 0 <= nr < n and 0 <= nc < m and not visited[nr][nc] and safe(nr, nc):
                visited[nr][nc] = True
                queue.append((nr, nc))
    return False
