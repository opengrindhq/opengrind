from collections import deque


def min_journey(grid: list[list[str]]) -> int:
    # Wrong on purpose: adds the gaps for the loaded leg without checking that any route is open.
    n, m = len(grid), len(grid[0])
    spots = {}
    for r in range(n):
        for c in range(m):
            if grid[r][c] in 'SPD':
                spots[grid[r][c]] = (r, c)
    sr, sc = spots['S']
    pr, pc = spots['P']
    er, ec = spots['D']

    dist = [[-1] * m for _ in range(n)]
    dist[sr][sc] = 0
    queue = deque([(sr, sc)])
    while queue:
        r, c = queue.popleft()
        for dr, dc in ((1, 0), (-1, 0), (0, 1), (0, -1)):
            nr, nc = r + dr, c + dc
            if 0 <= nr < n and 0 <= nc < m and dist[nr][nc] < 0 and grid[nr][nc] != '#':
                dist[nr][nc] = dist[r][c] + 1
                queue.append((nr, nc))
    if dist[pr][pc] < 0 or er < pr or ec < pc:
        return -1
    return dist[pr][pc] + (er - pr) + (ec - pc)
