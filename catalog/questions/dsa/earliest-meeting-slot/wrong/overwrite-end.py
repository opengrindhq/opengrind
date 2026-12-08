def earliest_slot(intervals: list[list[int]], duration: int) -> int:
    # Wrong on purpose: the cursor drops to each meeting's own end, forgetting a long meeting still busy.
    cursor = 0
    for start, end in sorted(intervals):
        if start - cursor >= duration:
            return cursor
        cursor = end
    return cursor if 1440 - cursor >= duration else -1
