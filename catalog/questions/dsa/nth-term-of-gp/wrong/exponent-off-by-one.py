def nth_term(n, a, r):
    # Wrong on purpose: the ratio is multiplied in one time too many.
    MOD = 10**9 + 7
    return a % MOD * pow(r, n, MOD) % MOD
