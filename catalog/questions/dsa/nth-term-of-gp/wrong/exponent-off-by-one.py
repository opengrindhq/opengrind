def nth_term(n, a, r):
    # Wrong on purpose: this multiplies n copies of the ratio, one too many.
    MOD = 10**9 + 7
    return a % MOD * pow(r, n, MOD) % MOD
