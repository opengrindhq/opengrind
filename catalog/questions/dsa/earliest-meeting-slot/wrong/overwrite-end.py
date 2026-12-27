def earliest_slot(intervals: list[list[int]], duration: int) -> int:
    # Wrong on purpose: the cursor drops to each meeting's own end, forgetting a long meeting still busy.
    meetings = sorted(intervals)
    cursor = 0
    for start, end in meetings:
        gap = start - cursor
        if gap >= duration:
            return cursor
        cursor = end
    rest = 1440 - cursor
    return cursor if rest >= duration else -1
