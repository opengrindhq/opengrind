MOD = 10**9 + 7


def count_paths_with_xor_value(grid, k):
    m, n = len(grid), len(grid[0])
    count = 0

    def walk(r, c, acc):
        nonlocal count
        acc ^= grid[r][c]
        if r == m - 1 and c == n - 1:
            if acc == k:
                count += 1
            return
        if r + 1 < m:
            walk(r + 1, c, acc)
        if c + 1 < n:
            walk(r, c + 1, acc)

    walk(0, 0, 0)
    return count % MOD
