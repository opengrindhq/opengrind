def count_positive_subsets(nums: list[int], k: int) -> int:
    MOD = 10**9 + 7
    n = len(nums)
    pos = neg = 0
    for x in nums:  # a zero is in neither group
        if x > 0:
            pos += 1
        elif x < 0:
            neg += 1
    fact = [1] * (n + 1)
    for i in range(1, n + 1):
        fact[i] = fact[i - 1] * i % MOD
    inv = [1] * (n + 1)
    # inv[i] undoes multiplying by i!, so it stands in for dividing by i!.
    inv[n] = pow(fact[n], MOD - 2, MOD)
    for i in range(n, 0, -1):
        inv[i - 1] = inv[i] * i % MOD

    def comb(a: int, b: int) -> int:
        if b < 0 or b > a:
            return 0
        return fact[a] * inv[b] % MOD * inv[a - b] % MOD

    total = 0
    for j in range(0, min(neg, k) + 1, 2):
        need = k - j
        neg_ways = comb(neg, j)
        pos_ways = comb(pos, need)
        ways = neg_ways * pos_ways % MOD
        total = (total + ways) % MOD
    return total
