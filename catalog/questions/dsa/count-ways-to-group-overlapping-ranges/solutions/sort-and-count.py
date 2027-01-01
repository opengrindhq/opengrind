def count_ways(ranges: list[list[int]]) -> int:
    MOD = 10**9 + 7
    ordered = sorted(ranges)
    ways = 1
    reach = -1  # the largest end seen in the current cluster
    for start, end in ordered:
        if start > reach:
            ways = ways * 2 % MOD
        reach = max(reach, end)
    return ways
