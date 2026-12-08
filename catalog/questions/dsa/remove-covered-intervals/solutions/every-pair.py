def remove_covered_intervals(intervals: list[list[int]]) -> int:
    kept = 0
    for a, b in intervals:
        covered = any(c <= a and b <= d for c, d in intervals if (c, d) != (a, b))
        if not covered:
            kept += 1
    return kept
