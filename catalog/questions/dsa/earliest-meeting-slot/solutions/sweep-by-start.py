def earliest_slot(intervals: list[list[int]], duration: int) -> int:
    meetings = sorted(intervals)
    cursor = 0  # every start before this one has been ruled out
    for start, end in meetings:
        gap = start - cursor  # the free time before this meeting, below 0 when they overlap
        if gap >= duration:
            return cursor
        cursor = max(cursor, end)
    rest = 1440 - cursor  # the free time after the last meeting
    return cursor if rest >= duration else -1
