def nth_term(n, a, r):
    MOD = 10**9 + 7
    result = 1
    base = r % MOD
    exponent = n - 1
    while exponent > 0:
        if exponent & 1:
            result = result * base % MOD
        base = base * base % MOD
        exponent >>= 1
    return a % MOD * result % MOD
