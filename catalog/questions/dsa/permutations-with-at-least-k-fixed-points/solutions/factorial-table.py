MOD = 10**9 + 7
DERANGEMENTS = [1, 0, 1, 2, 9]


def count_at_least_fixed(n: int, k: int) -> int:
    fact = [1] * (n + 1)
    for i in range(1, n + 1):
        fact[i] = fact[i - 1] * i % MOD
    total = 0
    for m in range(0, n - k + 1):
        choose = fact[n] * pow(fact[m] * fact[n - m] % MOD, MOD - 2, MOD) % MOD
        total = (total + choose * DERANGEMENTS[m]) % MOD
    return total
