MOD = 1000000007


def max_and_count(nums: list[int], k: int) -> list[int]:
    # Wrong on purpose: each bit is judged on its own, ignoring the bits already kept.
    ans = 0
    for b in range(30, -1, -1):
        if sum(1 for x in nums if (x >> b) & 1) >= k:
            ans |= 1 << b
    m = sum(1 for x in nums if (x & ans) == ans)
    num, den = 1, 1
    for i in range(k):
        num = num * (m - i) % MOD
        den = den * (i + 1) % MOD
    return [ans, num * pow(den, MOD - 2, MOD) % MOD]
