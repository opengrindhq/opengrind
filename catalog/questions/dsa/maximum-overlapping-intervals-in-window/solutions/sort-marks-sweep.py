def max_overlapping_in_window(intervals: list[list[int]], k: int) -> int:
    # Each interval is caught by window starts from start - k up to end.
    marks = []
    for start, end in intervals:
        marks.append((start - k, 1))
        marks.append((end + 1, -1))
    # At the same spot, removals sort first, so a touching window is never double counted.
    marks.sort()
    best = 0
    current = 0
    for _, change in marks:
        current += change
        best = max(best, current)
    return best
