MOD = 10**9 + 7


def count_partitions(arr: list[int], diff: int) -> int:
    # Wrong on purpose: no parity check, so an odd total is rounded down.
    total = sum(arr)
    if diff > total:
        return 0
    doubled = total + diff
    target = doubled // 2
    ways = [0] * (target + 1)
    ways[0] = 1
    for value in arr:
        for s in range(target, value - 1, -1):
            ways[s] = (ways[s] + ways[s - value]) % MOD
    return ways[target]
