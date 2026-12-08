from collections import deque


def min_journey(grid: list[list[str]]) -> int:
    n, m = len(grid), len(grid[0])
    spots = {}
    for r in range(n):
        for c in range(m):
            if grid[r][c] in 'SPD':
                spots[grid[r][c]] = (r, c)
    sr, sc = spots['S']
    pr, pc = spots['P']
    er, ec = spots['D']

    # Leg one: fewest steps from S to P in four directions.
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
    if dist[pr][pc] < 0:
        return -1

    # Leg two: mark the cells reachable from P going only down or right.
    reach = [[False] * m for _ in range(n)]
    for r in range(pr, n):
        for c in range(pc, m):
            if grid[r][c] == '#':
                continue
            if r == pr and c == pc:
                reach[r][c] = True
            else:
                reach[r][c] = (r > pr and reach[r - 1][c]) or (c > pc and reach[r][c - 1])
    if not reach[er][ec]:
        return -1
    return dist[pr][pc] + (er - pr) + (ec - pc)
