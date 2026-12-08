def cherry_pickup(grid):
    n = len(grid)
    if grid[0][0] == -1 or grid[n - 1][n - 1] == -1:
        return 0
    NEG = -10**9
    # best[r1][r2]: most cherries so far with walker one in row r1 and walker two in row r2 on the same diagonal.
    best = [[NEG] * n for _ in range(n)]
    best[0][0] = grid[0][0]
    for t in range(1, 2 * n - 1):
        nxt = [[NEG] * n for _ in range(n)]
        lo, hi = max(0, t - n + 1), min(n - 1, t)
        for r1 in range(lo, hi + 1):
            c1 = t - r1
            if grid[r1][c1] == -1:
                continue
            for r2 in range(r1, hi + 1):
                c2 = t - r2
                if grid[r2][c2] == -1:
                    continue
                prev = NEG
                for p1 in (r1, r1 - 1):
                    for p2 in (r2, r2 - 1):
                        if p1 >= 0 and p2 >= 0 and best[p1][p2] > prev:
                            prev = best[p1][p2]
                if prev == NEG:
                    continue
                # Both walkers on one cell pick its cherry once.
                nxt[r1][r2] = prev + grid[r1][c1] + (grid[r2][c2] if r1 != r2 else 0)
        best = nxt
    return max(best[n - 1][n - 1], 0)
