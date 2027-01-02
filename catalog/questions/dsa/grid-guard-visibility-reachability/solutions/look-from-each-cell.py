from collections import deque


def can_reach(grid: list[list[int]], target_row: int, target_col: int) -> bool:
    n, m = len(grid), len(grid[0])
    safe = [[False] * m for _ in range(n)]
    # Each empty cell looks along four lines. It is safe when no look ends at a guard.
    for r in range(n):
        for c in range(m):
            stops = []  # where each look from this cell ended
            if grid[r][c] != 0:
                continue
            guarded = False
            for dr, dc in ((1, 0), (-1, 0), (0, 1), (0, -1)):
                rr, cc = r + dr, c + dc
                while 0 <= rr < n and 0 <= cc < m and grid[rr][cc] == 0:
                    rr, cc = rr + dr, cc + dc
                stops.append((rr, cc))
                if 0 <= rr < n and 0 <= cc < m and grid[rr][cc] == 2:
                    guarded = True
                    break
            safe[r][c] = not guarded

    # Enter at every safe corner and spread over safe cells only.
    if not safe[target_row][target_col]:
        return False
    visited = [[False] * m for _ in range(n)]
    queue = deque()
    for row, col in ((0, 0), (0, m - 1), (n - 1, 0), (n - 1, m - 1)):
        if safe[row][col] and not visited[row][col]:
            visited[row][col] = True
            queue.append((row, col))
    while queue:
        row, col = queue.popleft()
        if row == target_row and col == target_col:
            return True
        added = []
        for nr, nc in ((row + 1, col), (row - 1, col), (row, col + 1), (row, col - 1)):
            if 0 <= nr < n and 0 <= nc < m and not visited[nr][nc] and safe[nr][nc]:
                visited[nr][nc] = True
                added.append((nr, nc))
        queue.extend(added)
    return False
