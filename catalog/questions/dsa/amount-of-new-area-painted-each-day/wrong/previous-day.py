def paint_new_area(intervals: list[list[int]]) -> list[int]:
    # Wrong on purpose: only the overlap with the previous day's range is subtracted.
    result = []
    prev = None
    for start, end in intervals:
        total = end - start
        if prev is not None:
            total -= max(0, min(end, prev[1]) - max(start, prev[0]))
        result.append(total)
        prev = (start, end)
    return result
