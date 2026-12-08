def nth_term(n: int) -> int:
    MOD = 10**9 + 7
    a, b = 1, 1
    for _ in range(n - 1):
        a, b = b, (2 * b + 3 * a) % MOD
    return b
