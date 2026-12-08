MOD = 1000000007
LIMIT = 1000


def count_factorizations(nums: list[int]) -> int:
    total = sum(nums)
    fact = [1] * (LIMIT + 1)
    for i in range(1, LIMIT + 1):
        fact[i] = fact[i - 1] * i % MOD
    inv_fact = [1] * (LIMIT + 1)
    inv_fact[LIMIT] = pow(fact[LIMIT], MOD - 2, MOD)
    for i in range(LIMIT, 0, -1):
        inv_fact[i - 1] = inv_fact[i] * i % MOD

    def comb(n: int, r: int) -> int:
        if r < 0 or r > n:
            return 0
        return fact[n] * inv_fact[r] % MOD * inv_fact[n - r] % MOD

    # ways[m]: sequences of m numbers (1 allowed) with product X. Each prime's exponent splits on its own.
    ways = [0] * (total + 1)
    for m in range(1, total + 1):
        w = 1
        for a in nums:
            w = w * comb(a + m - 1, m - 1) % MOD
        ways[m] = w

    result = 0
    for k in range(1, total + 1):
        # Inclusion-exclusion: j of the k positions are forced to be 1.
        for j in range(k + 1):
            term = comb(k, j) * ways[k - j] % MOD
            result += -term if j % 2 else term
    return result % MOD
