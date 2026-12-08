def count_ways(ranges: list[list[int]]) -> int:
    MOD = 10**9 + 7
    clusters = 0
    reach = -1  # the largest end seen in the current cluster
    for start, end in sorted(ranges):
        if start > reach:
            clusters += 1
        reach = max(reach, end)
    return pow(2, clusters, MOD)
