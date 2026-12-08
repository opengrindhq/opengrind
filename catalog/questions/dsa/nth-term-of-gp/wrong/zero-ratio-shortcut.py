def nth_term(n, a, r):
    # Wrong on purpose: a zero ratio is treated as an all-zero progression.
    MOD = 10**9 + 7
    if r == 0:
        return 0
    return a % MOD * pow(r, n - 1, MOD) % MOD
