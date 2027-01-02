from math import gcd

MOD = 1_000_000_007


def subsequence_pair_count(nums):
    top = max(nums)
    # ways[a][b] is how many splits so far give the first side GCD a and the second GCD b. 0 is an empty side.
    ways = [[0] * (top + 1) for _ in range(top + 1)]
    ways[0][0] = 1
    for x in nums:
        before = ways
        ways = [row[:] for row in before]  # x is left out
        with_x = [gcd(a, x) for a in range(top + 1)]
        reached = [(a, b) for a in range(top + 1) for b in range(top + 1) if before[a][b]]
        for a, b in reached:
            count = before[a][b]
            new_a, new_b = with_x[a], with_x[b]
            ways[new_a][b] = (ways[new_a][b] + count) % MOD  # x joins the first side
            ways[a][new_b] = (ways[a][new_b] + count) % MOD  # x joins the second side
    return sum(ways[g][g] for g in range(1, top + 1)) % MOD
