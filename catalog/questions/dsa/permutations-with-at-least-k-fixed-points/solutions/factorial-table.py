MOD = 10**9 + 7
# DERANGEMENTS[m]: the orders of m unfixed positions that leave none of them fixed.
DERANGEMENTS = [1, 0, 1, 2, 9]


def count_at_least_fixed(n: int, k: int) -> int:
    fact = [1] * (n + 1)
    for i in range(1, n + 1):
        fact[i] = fact[i - 1] * i % MOD
    most = n - k  # at least k fixed means at most this many unfixed
    total = 0
    for m in range(0, most + 1):
        fixed = n - m
        choose = fact[n] * pow(fact[m] * fact[fixed] % MOD, MOD - 2, MOD) % MOD
        orders = DERANGEMENTS[m]
        term = choose * orders
        total = (total + term) % MOD
    return total
