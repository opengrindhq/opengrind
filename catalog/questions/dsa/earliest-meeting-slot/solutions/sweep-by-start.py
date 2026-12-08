def earliest_slot(intervals: list[list[int]], duration: int) -> int:
    cursor = 0
    for start, end in sorted(intervals):
        if start - cursor >= duration:
            return cursor
        cursor = max(cursor, end)
    return cursor if 1440 - cursor >= duration else -1
