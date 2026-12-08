def max_overlapping_in_window(intervals: list[list[int]], k: int) -> int:
    # Wrong on purpose: k is ignored, so only intervals that share one number are counted.
    marks = []
    for start, end in intervals:
        marks.append((start, 1))
        marks.append((end + 1, -1))
    marks.sort()
    best = 0
    current = 0
    for _, change in marks:
        current += change
        best = max(best, current)
    return best
