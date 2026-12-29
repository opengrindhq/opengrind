MOD = 1000000007


def max_and_count(nums: list[int], k: int) -> list[int]:
    ans = 0
    for b in range(30, -1, -1):
        cand = ans | (1 << b)  # the bits kept so far, plus this one
        cnt = sum(1 for x in nums if (x & cand) == cand)
        if cnt >= k:
            ans = cand
    m = sum(1 for x in nums if (x & ans) == ans)
    # Picks of k out of m: the picks in order, divided by the orders of one pick.
    num, den = 1, 1
    for i in range(k):
        left = m - i  # values still free for the next place
        num = num * left % MOD
        den = den * (i + 1) % MOD
    return [ans, num * pow(den, MOD - 2, MOD) % MOD]
