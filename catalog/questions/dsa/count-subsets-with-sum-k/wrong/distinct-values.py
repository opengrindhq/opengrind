MOD = 10**9 + 7


def count_subsets(arr: list[int], k: int) -> int:
    # Wrong on purpose: equal values are treated as one value.
    ways = [0] * (k + 1)
    ways[0] = 1
    for value in sorted(set(arr)):
        for total in range(k, value - 1, -1):
            ways[total] = (ways[total] + ways[total - value]) % MOD
    return ways[k]
