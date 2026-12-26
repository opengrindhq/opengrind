def nth_term(n, a, r):
    # Wrong on purpose: with a zero ratio, term 1 is still a, not zero.
    MOD = 10**9 + 7
    if r == 0:
        return 0
    return a % MOD * pow(r, n - 1, MOD) % MOD
