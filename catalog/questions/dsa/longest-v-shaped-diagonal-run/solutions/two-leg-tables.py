# Directions in clockwise order on the screen: down-right, down-left, up-left, up-right.
D = [(1, 1), (1, -1), (-1, -1), (-1, 1)]


def nxt(v):
    return 0 if v == 2 else 2


def len_of_v_diagonal(grid):
    n, m = len(grid), len(grid[0])
    # arrive[k][i][j]: longest valid run that ends at (i, j), having moved in direction k from a 1.
    # leave[k][i][j]: longest valid run that starts at (i, j) and moves in direction k.
    arrive = [[[0] * m for _ in range(n)] for _ in range(4)]
    leave = [[[0] * m for _ in range(n)] for _ in range(4)]
    for k, (di, dj) in enumerate(D):
        cur = arrive[k]
        rows = range(n) if di == 1 else range(n - 1, -1, -1)
        for i in rows:
            pi = i - di
            for j in range(m):
                v = grid[i][j]
                if v == 1:
                    cur[i][j] = 1
                    continue
                pj = j - dj
                if 0 <= pi < n and 0 <= pj < m and cur[pi][pj] and v == nxt(grid[pi][pj]):
                    cur[i][j] = cur[pi][pj] + 1
    for k, (di, dj) in enumerate(D):
        cur = leave[k]
        rows = range(n - 1, -1, -1) if di == 1 else range(n)
        for i in rows:
            si = i + di
            for j in range(m):
                sj = j + dj
                if 0 <= si < n and 0 <= sj < m and grid[si][sj] == nxt(grid[i][j]):
                    cur[i][j] = 1 + leave[k][si][sj]
                else:
                    cur[i][j] = 1
    ans = 0
    for k in range(4):
        k2 = (k + 1) % 4
        di2, dj2 = D[k2]
        for i in range(n):
            for j in range(m):
                a = arrive[k][i][j]
                if not a:
                    continue
                ans = max(ans, a)
                ti, tj = i + di2, j + dj2
                if 0 <= ti < n and 0 <= tj < m and grid[ti][tj] == nxt(grid[i][j]):
                    ans = max(ans, a + leave[k2][ti][tj])
    return ans
