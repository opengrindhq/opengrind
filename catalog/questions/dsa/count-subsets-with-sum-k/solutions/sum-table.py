MOD = 10**9 + 7


def count_subsets(arr: list[int], k: int) -> int:
    ways = [0] * (k + 1)
    ways[0] = 1  # the empty choice makes 0
    for value in arr:
        # Walk the totals downwards, so each position is used at most once.
        for total in range(k, value - 1, -1):
            rest = total - value
            skip = ways[total]  # the subsets without this value
            take = ways[rest]  # the subsets with it
            ways[total] = (skip + take) % MOD
    return ways[k]
