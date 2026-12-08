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
        # Wrong on purpose: a gap of exactly k is treated as too wide.
        while j + 1 < groups and merged[j + 1][0] - merged[i][1] < k:
            j += 1
        best = max(best, j - i + 1)
    return groups - best + 1
