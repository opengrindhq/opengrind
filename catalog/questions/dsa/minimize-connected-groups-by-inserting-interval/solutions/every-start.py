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
    # Try every first group, and extend the run as far as k allows.
    for i in range(groups):
        reach = merged[i][1] + k
        for j in range(i, groups):
            if merged[j][0] > reach:
                break
            size = j - i + 1
            best = max(best, size)
    return groups - best + 1
