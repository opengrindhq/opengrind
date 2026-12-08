def nth_term(n, a, r):
    MOD = 10**9 + 7
    value = a % MOD
    for _ in range(n - 1):
        value = value * r % MOD
    return value
