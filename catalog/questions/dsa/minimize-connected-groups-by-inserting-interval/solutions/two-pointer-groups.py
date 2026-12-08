def min_groups(intervals: list[list[int]], k: int) -> int:
    merged: list[list[int]] = []
    for lo, hi in sorted(intervals):
        if merged and lo <= merged[-1][1]:
            merged[-1][1] = max(merged[-1][1], hi)
        else:
            merged.append([lo, hi])
    groups = len(merged)
    best = 1
    j = 0
    for i in range(groups):
        j = max(j, i)
        # The new interval can cover the whole run from group i to group j if the gap is at most k.
        while j + 1 < groups and merged[j + 1][0] - merged[i][1] <= k:
            j += 1
        best = max(best, j - i + 1)
    # Bridging best groups into one removes best - 1 groups.
    return groups - best + 1
