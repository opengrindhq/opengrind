MOD = 10**9 + 7


def max_product_path(grid: list[list[int]]) -> int:
    m, n = len(grid), len(grid[0])
    # best[r][c] and worst[r][c]: the largest and the smallest product of any path that reaches cell (r, c).
    best = [[0] * n for _ in range(m)]
    worst = [[0] * n for _ in range(m)]
    for r in range(m):
        for c in range(n):
            v = grid[r][c]
            if r == 0 and c == 0:
                best[r][c] = worst[r][c] = v
                continue
            # A negative number swaps the order, so the largest product can come from the smallest one before it.
            above = [best[r - 1][c], worst[r - 1][c]] if r > 0 else []
            left = [best[r][c - 1], worst[r][c - 1]] if c > 0 else []
            from_above = [x * v for x in above]
            from_left = [x * v for x in left]
            best[r][c] = max(from_above + from_left)
            worst[r][c] = min(from_above + from_left)
    result = best[m - 1][n - 1]
    return -1 if result < 0 else result % MOD
