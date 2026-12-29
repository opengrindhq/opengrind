# Directions in clockwise order on the screen: down-right, down-left, up-left, up-right.
D = [(1, 1), (1, -1), (-1, -1), (-1, 1)]
# AFTER[v] is the value that must come right after v on a run.
AFTER = [2, 2, 0]


def len_of_v_diagonal(grid):
    n, m = len(grid), len(grid[0])
    inside = lambda i, j: 0 <= i < n and 0 <= j < m
    # Whether the pattern goes on from (i, j) to the cell at (i + di, j + dj). False when either is off the grid.
    fits = lambda i, j, di, dj: inside(i, j) and inside(i + di, j + dj) and grid[i + di][j + dj] == AFTER[grid[i][j]]
    # arrive[k][i][j]: longest valid run that ends at (i, j), having moved in direction k from a 1. 0 if none does.
    # leave[k][i][j]: longest stretch that starts at (i, j), moves in direction k and keeps the pattern.
    arrive = [[[0] * m for _ in range(n)] for _ in range(4)]
    leave = [[[0] * m for _ in range(n)] for _ in range(4)]
    for k, (di, dj) in enumerate(D):
        came = arrive[k]
        # The cell behind (i, j) must be counted first.
        for i in range(n) if di == 1 else range(n - 1, -1, -1):
            goes_on = lambda j: fits(i - di, j - dj, di, dj) and came[i - di][j - dj]
            came[i] = [1 if grid[i][j] == 1 else came[i - di][j - dj] + 1 if goes_on(j) else 0 for j in range(m)]
    for way, (di, dj) in enumerate(D):
        goes = leave[way]
        # The cell ahead of (i, j) must be counted first.
        for i in range(n - 1, -1, -1) if di == 1 else range(n):
            goes[i] = [1 + goes[i + di][j + dj] if fits(i, j, di, dj) else 1 for j in range(m)]
    best = 0
    for k1 in range(4):
        k2 = (k1 + 1) % 4
        di, dj = D[k2]
        # joined[i][j]: the longest run that arrives at (i, j) in direction k1 and turns there. 0 if none arrives.
        joined = [[arrive[k1][i][j] and arrive[k1][i][j] + (leave[k2][i + di][j + dj] if fits(i, j, di, dj) else 0)
                   for j in range(m)] for i in range(n)]
        best = max(best, max(map(max, joined)))
    return best
