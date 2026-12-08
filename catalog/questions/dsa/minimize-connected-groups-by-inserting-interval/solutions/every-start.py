def min_groups(intervals: list[list[int]], k: int) -> int:
    merged: list[list[int]] = []
    for lo, hi in sorted(intervals):
        if merged and lo <= merged[-1][1]:
            merged[-1][1] = max(merged[-1][1], hi)
        else:
            merged.append([lo, hi])
    best = 1
    # Try every first group, and extend the run as far as k allows.
    for i in range(len(merged)):
        for j in range(i, len(merged)):
            if merged[j][0] - merged[i][1] > k:
                break
            best = max(best, j - i + 1)
    return len(merged) - best + 1
