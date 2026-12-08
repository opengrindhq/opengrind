import math


def poor_pigs(buckets: int, minutes_to_die: int, minutes_to_test: int) -> int:
    rounds = minutes_to_test // minutes_to_die
    if buckets <= 1:
        return 0

    max_p = 15
    dp = [[1] * (rounds + 1) for _ in range(max_p + 1)]

    for r in range(1, rounds + 1):
        for p in range(1, max_p + 1):
            dp[p][r] = sum(math.comb(p, k) * dp[p - k][r - 1] for k in range(p + 1))

    for p in range(max_p + 1):
        if dp[p][rounds] >= buckets:
            return p
    return max_p
