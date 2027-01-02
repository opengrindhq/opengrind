from collections import deque


def can_reach(grid: list[list[int]], target_row: int, target_col: int) -> bool:
    n, m = len(grid), len(grid[0])
    seen = [[False] * m for _ in range(n)]
    # Each guard walks outward in four directions until something stops its sight.
    for gr in range(n):
        for gc in range(m):
            if grid[gr][gc] != 2:
                continue
            for dr, dc in ((1, 0), (-1, 0), (0, 1), (0, -1)):
                rr, cc = gr + dr, gc + dc
                while 0 <= rr < n and 0 <= cc < m and grid[rr][cc] == 0:
                    seen[rr][cc] = True
                    rr, cc = rr + dr, cc + dc

    # Enter at every safe corner and spread over safe cells only.
    if grid[target_row][target_col] != 0 or seen[target_row][target_col]:
        return False
    visited = [[False] * m for _ in range(n)]
    queue = deque()
    for row, col in ((0, 0), (0, m - 1), (n - 1, 0), (n - 1, m - 1)):
        if grid[row][col] == 0 and not seen[row][col] and not visited[row][col]:
            visited[row][col] = True
            queue.append((row, col))
    while queue:
        row, col = queue.popleft()
        if row == target_row and col == target_col:
            return True
        added = []
        for nr, nc in ((row + 1, col), (row - 1, col), (row, col + 1), (row, col - 1)):
            if 0 <= nr < n and 0 <= nc < m and not visited[nr][nc] and grid[nr][nc] == 0 and not seen[nr][nc]:
                visited[nr][nc] = True
                added.append((nr, nc))
        queue.extend(added)
    return False
