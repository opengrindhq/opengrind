def count_ways(ranges: list[list[int]]) -> int:
    # Wrong on purpose: a range that starts right after the cluster ends is joined to it.
    MOD = 10**9 + 7
    clusters = 0
    reach = -2
    for start, end in sorted(ranges):
        if start > reach + 1:
            clusters += 1
        reach = max(reach, end)
    return pow(2, clusters, MOD)
