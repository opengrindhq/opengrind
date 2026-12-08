def count_tilings(n: int) -> int:
    # Wrong on purpose: the recurrence for dominoes and L-trominoes, which has no squares.
    MOD = 10**9 + 7
    f = [1, 1, 2]
    if n <= 2:
        return f[n]
    for i in range(3, n + 1):
        f.append((2 * f[-1] + f[-3]) % MOD)
    return f[n]
