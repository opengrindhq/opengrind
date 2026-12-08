MOD = 1_000_000_007


def count_gapped_combinations(coins: list[int], target: int, gap: int) -> int:
    # Wrong on purpose: plain coin change counting, the gap rule is never checked.
    ways = [1] + [0] * target
    for c in coins:
        for s in range(c, target + 1):
            ways[s] = (ways[s] + ways[s - c]) % MOD
    return ways[target]
