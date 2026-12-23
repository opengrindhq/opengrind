MOD = 10**9 + 7


def count_partitions(arr: list[int], diff: int) -> int:
    total = sum(arr)
    # S1 adds up to diff more than S2, so total + diff is S1's sum twice.
    doubled = total + diff
    if doubled % 2 or diff > total:
        return 0
    target = doubled // 2
    ways = [0] * (target + 1)
    ways[0] = 1  # the empty choice reaches sum 0
    for value in arr:
        # Going down, ways[rest] has not counted this value yet, so each position is used at most once.
        for s in range(target, value - 1, -1):
            rest = s - value
            skip = ways[s]  # value goes to S2
            take = ways[rest]  # value goes to S1
            ways[s] = (skip + take) % MOD
    return ways[target]
