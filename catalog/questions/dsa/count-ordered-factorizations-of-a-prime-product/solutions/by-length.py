MOD = 1000000007


def count_factorizations(nums: list[int]) -> int:
    total = sum(nums)
    # The largest top number is an exponent plus a length, and neither is above total.
    limit = 2 * total
    fact = [1] * (limit + 1)
    for i in range(1, limit + 1):
        fact[i] = fact[i - 1] * i % MOD
    inv_fact = [1] * (limit + 1)
    inv_fact[limit] = pow(fact[limit], MOD - 2, MOD)
    for i in range(limit, 0, -1):
        inv_fact[i - 1] = inv_fact[i] * i % MOD

    def comb(n: int, r: int) -> int:
        if r < 0 or r > n:
            return 0
        return fact[n] * inv_fact[r] % MOD * inv_fact[n - r] % MOD

    # ways[m]: sequences of m numbers (1 allowed) with product X. Each prime's copies are shared out on their own.
    ways = [0] * (total + 1)
    for m in range(1, total + 1):
        w = 1
        for a in nums:
            # The copies and the dividers stand in a row: choose which spots hold the dividers.
            dividers = m - 1
            spots = a + dividers
            splits = comb(spots, dividers)
            w = w * splits % MOD
        ways[m] = w

    result = 0
    for k in range(1, total + 1):
        # Inclusion-exclusion: j of the k numbers are set to 1. exact ends as the sequences with no 1.
        exact = 0
        for j in range(k + 1):
            free = k - j
            pick = comb(k, j)
            term = pick * ways[free] % MOD
            exact += -term if j % 2 else term
        result += exact
    return result % MOD
