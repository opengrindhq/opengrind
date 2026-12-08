MOD = 10**9 + 7


def count_subsets(arr: list[int], k: int) -> int:
    # Wrong on purpose: walks the totals upwards, so a value can be used again.
    ways = [0] * (k + 1)
    ways[0] = 1
    for value in arr:
        for total in range(value, k + 1):
            ways[total] = (ways[total] + ways[total - value]) % MOD
    return ways[k]
