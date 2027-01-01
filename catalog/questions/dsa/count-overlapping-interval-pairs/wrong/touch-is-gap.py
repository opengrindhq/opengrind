def count_overlapping_pairs(start: list[int], end: list[int]) -> int:
    # Wrong on purpose: an interval ending exactly where another starts is counted as finished.
    n = len(start)
    starts = sorted(start)
    ends = sorted(end)
    total = n * (n - 1) // 2
    gaps = 0
    j = 0
    for s in starts:
        while j < n and ends[j] <= s:
            j += 1
        gaps += j
    return total - gaps
