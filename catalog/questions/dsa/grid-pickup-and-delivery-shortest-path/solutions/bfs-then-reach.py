from collections import deque


def min_journey(grid: list[list[str]]) -> int:
    n, m = len(grid), len(grid[0])
    spots = {grid[r][c]: (r, c) for r in range(n) for c in range(m) if grid[r][c] in 'SPD'}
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
    for row in range(pr, n):
        for col in range(pc, m):
            if grid[row][col] == '#':
                continue
            if row == pr and col == pc:
                reach[row][col] = True
            else:
                from_above = row > pr and reach[row - 1][col]
                from_left = col > pc and reach[row][col - 1]
                reach[row][col] = from_above or from_left
    if not reach[er][ec]:
        return -1
    # Every route down and right from P to D has this same length.
    first = dist[pr][pc]
    second = (er - pr) + (ec - pc)
    return first + second
