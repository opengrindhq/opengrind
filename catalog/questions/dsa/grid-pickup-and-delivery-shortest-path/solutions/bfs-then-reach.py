from collections import deque


def min_journey(grid: list[list[str]]) -> int:
    n, m = len(grid), len(grid[0])
    # Where each letter is. Only the entries for S, P and D are used.
    spots = {grid[r][c]: (r, c) for r in range(n) for c in range(m)}
    sr, sc = spots['S']
    pr, pc = spots['P']
    er, ec = spots['D']

    # Leg one: fewest steps from S to P in four directions.
    dist = [[-1] * m for _ in range(n)]
    dist[sr][sc] = 0
    queue = deque([(sr, sc)])
    while queue:
        r, c = queue.popleft()
        steps = dist[r][c] + 1  # what a neighbour reached from here gets
        fresh = [(r + dr, c + dc) for dr, dc in ((1, 0), (-1, 0), (0, 1), (0, -1))
                 if 0 <= r + dr < n and 0 <= c + dc < m
                 and dist[r + dr][c + dc] < 0 and grid[r + dr][c + dc] != '#']
        for nr, nc in fresh:
            dist[nr][nc] = steps
        queue.extend(fresh)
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
                from_above = r > pr and reach[r - 1][c]
                from_left = c > pc and reach[r][c - 1]
                reach[r][c] = from_above or from_left
    if not reach[er][ec]:
        return -1
    # Every route down and right from P to D has this same length.
    first = dist[pr][pc]
    second = (er - pr) + (ec - pc)
    return first + second
