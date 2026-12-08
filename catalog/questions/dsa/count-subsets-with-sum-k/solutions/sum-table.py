MOD = 10**9 + 7


def count_subsets(arr: list[int], k: int) -> int:
    ways = [0] * (k + 1)
    ways[0] = 1  # the empty choice reaches sum 0
    for value in arr:
        # Walk the sums downwards, so each position is used at most once.
        for total in range(k, value - 1, -1):
            ways[total] = (ways[total] + ways[total - value]) % MOD
    return ways[k]
