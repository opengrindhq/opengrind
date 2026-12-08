def count_positive_subsets(nums: list[int], k: int) -> int:
    # Wrong on purpose: zeros are counted together with the positives.
    MOD = 10**9 + 7
    n = len(nums)
    pos = sum(1 for x in nums if x >= 0)
    neg = sum(1 for x in nums if x < 0)
    fact = [1] * (n + 1)
    for i in range(1, n + 1):
        fact[i] = fact[i - 1] * i % MOD
    inv = [1] * (n + 1)
    inv[n] = pow(fact[n], MOD - 2, MOD)
    for i in range(n, 0, -1):
        inv[i - 1] = inv[i] * i % MOD

    def comb(a: int, b: int) -> int:
        if b < 0 or b > a:
            return 0
        return fact[a] * inv[b] % MOD * inv[a - b] % MOD

    total = 0
    for j in range(0, min(neg, k) + 1, 2):
        total = (total + comb(neg, j) * comb(pos, k - j)) % MOD
    return total
