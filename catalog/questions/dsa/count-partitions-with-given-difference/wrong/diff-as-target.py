MOD = 10**9 + 7


def count_partitions(arr: list[int], diff: int) -> int:
    # Wrong on purpose: counts the subsets that add up to the difference itself.
    if diff == 0:
        target = 0
    else:
        target = diff
    ways = [0] * (target + 1)
    ways[0] = 1
    for value in arr:
        for s in range(target, value - 1, -1):
            ways[s] = (ways[s] + ways[s - value]) % MOD
    return ways[target]
