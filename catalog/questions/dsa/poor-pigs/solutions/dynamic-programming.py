import math


def poor_pigs(buckets: int, minutes_to_die: int, minutes_to_test: int) -> int:
    rounds = minutes_to_test // minutes_to_die
    if buckets <= 1:
        return 0

    max_p = 15  # one round is the worst case, and 2^15 is far past 1000 buckets
    # dp[p][r]: the most buckets p pigs can settle in r rounds
    dp = [[1] * (rounds + 1) for _ in range(max_p + 1)]

    for r in range(1, rounds + 1):
        rest = r - 1  # rounds left after this one
        for p in range(1, max_p + 1):
            # k pigs die: comb(p, k) ways to pick them, and p - k pigs go on
            dp[p][r] = sum(math.comb(p, k) * dp[p - k][rest] for k in range(p + 1))

    for p in range(max_p + 1):
        if dp[p][rounds] >= buckets:
            return p
    return max_p
