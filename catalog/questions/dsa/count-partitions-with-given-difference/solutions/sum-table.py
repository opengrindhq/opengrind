MOD = 10**9 + 7


def count_partitions(arr: list[int], diff: int) -> int:
    total = sum(arr)
    if (total + diff) % 2 or diff > total:
        return 0
    # S1 must reach this sum: S1 minus S2 is then 2 * target - total, which equals diff.
    target = (total + diff) // 2
    ways = [0] * (target + 1)
    ways[0] = 1  # the empty choice reaches sum 0
    for value in arr:
        # Walk the sums downwards, so each position is used at most once.
        for s in range(target, value - 1, -1):
            ways[s] = (ways[s] + ways[s - value]) % MOD
    return ways[target]
