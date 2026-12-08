def count_pairings(n: int) -> int:
    # Wrong on purpose: Fibonacci counts, with no choice of partner.
    MOD = 10**9 + 7
    a, b = 1, 1
    for _ in range(2, n + 1):
        a, b = b, (a + b) % MOD
    return b
