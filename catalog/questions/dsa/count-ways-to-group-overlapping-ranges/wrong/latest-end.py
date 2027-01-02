def count_ways(ranges: list[list[int]]) -> int:
    # Wrong on purpose: keeps the end of the latest range, even when an earlier range reaches further.
    MOD = 10**9 + 7
    ways = 1
    reach = -1
    for start, end in sorted(ranges):
        if start > reach:
            ways = ways * 2 % MOD
        reach = end
    return ways
