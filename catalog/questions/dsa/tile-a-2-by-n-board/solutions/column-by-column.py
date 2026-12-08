def count_tilings(n):
    MOD = 10**9 + 7
    # a and b are the counts for the two widths just before the current one, starting at widths 0 and 1.
    a, b = 1, 1
    for _ in range(n - 1):
        a, b = b, (a + b) % MOD
    return b
