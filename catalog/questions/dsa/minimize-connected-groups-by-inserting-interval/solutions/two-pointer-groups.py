def min_groups(intervals: list[list[int]], k: int) -> int:
    ordered = sorted(intervals)
    merged: list[list[int]] = []
    for lo, hi in ordered:
        if merged and lo <= merged[-1][1]:
            merged[-1][1] = max(merged[-1][1], hi)
        else:
            merged.append([lo, hi])
    groups = len(merged)
    best = 1
    j = 0
    for i in range(groups):
        # Starting where group i ends, the new interval gets as far as reach.
        reach = merged[i][1] + k
        j = max(j, i)
        while j + 1 < groups and merged[j + 1][0] <= reach:
            j += 1
        size = j - i + 1
        best = max(best, size)
    # Joining best groups into one removes best - 1 groups.
    return groups - best + 1
