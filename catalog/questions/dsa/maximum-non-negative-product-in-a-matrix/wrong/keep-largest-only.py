MOD = 10**9 + 7


def max_product_path(grid: list[list[int]]) -> int:
    # Wrong on purpose: only the largest product to each cell is kept, so a very negative product that
    # would turn largest after the next negative number is thrown away.
    m, n = len(grid), len(grid[0])
    best = [[0] * n for _ in range(m)]
    for r in range(m):
        for c in range(n):
            v = grid[r][c]
            if r == 0 and c == 0:
                best[r][c] = v
                continue
            above = [best[r - 1][c]] if r > 0 else []
            left = [best[r][c - 1]] if c > 0 else []
            from_above = [x * v for x in above]
            from_left = [x * v for x in left]
            best[r][c] = max(from_above + from_left)
    result = best[m - 1][n - 1]
    return -1 if result < 0 else result % MOD
