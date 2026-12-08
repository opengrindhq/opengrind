MOD = 1000000007


def max_and_count(nums: list[int], k: int) -> list[int]:
    ans = 0
    for b in range(30, -1, -1):
        cand = ans | (1 << b)
        if sum(1 for x in nums if (x & cand) == cand) >= k:
            ans = cand
    m = sum(1 for x in nums if (x & ans) == ans)
    num, den = 1, 1
    for i in range(k):
        num = num * (m - i) % MOD
        den = den * (i + 1) % MOD
    return [ans, num * pow(den, MOD - 2, MOD) % MOD]
