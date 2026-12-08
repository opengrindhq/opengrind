MOD = 10**9 + 7
DERANGEMENTS = [1, 0, 1, 2, 9]


def count_at_least_fixed(n: int, k: int) -> int:
    # Wrong on purpose: only considers up to three positions that are not fixed.
    total = 0
    for m in range(0, min(n - k, 3) + 1):
        falling = 1
        fact = 1
        for i in range(m):
            falling = falling * ((n - i) % MOD) % MOD
            fact *= i + 1
        choose = falling * pow(fact, MOD - 2, MOD) % MOD
        total = (total + choose * DERANGEMENTS[m]) % MOD
    return total
