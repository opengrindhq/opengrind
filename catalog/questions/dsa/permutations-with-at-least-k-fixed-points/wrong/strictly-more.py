MOD = 10**9 + 7
# DERANGEMENTS[m]: the orders of m unfixed positions that leave none of them fixed.
DERANGEMENTS = [1, 0, 1, 2, 9]


def count_at_least_fixed(n: int, k: int) -> int:
    # Wrong on purpose: when k equals n, the permutation with every position fixed is missed and the answer is 0.
    if k == n:
        return 0
    most = n - k
    total = 0
    for m in range(0, most + 1):
        falling = 1
        fact = 1
        for i in range(m):
            falling = falling * ((n - i) % MOD) % MOD
            fact *= i + 1
        choose = falling * pow(fact, MOD - 2, MOD) % MOD
        orders = DERANGEMENTS[m]
        term = choose * orders
        total = (total + term) % MOD
    return total
