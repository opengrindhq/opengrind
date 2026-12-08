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
            options = []
            if r > 0:
                options.append(v * best[r - 1][c])
            if c > 0:
                options.append(v * best[r][c - 1])
            best[r][c] = max(options)
    result = best[m - 1][n - 1]
    return -1 if result < 0 else result % MOD
