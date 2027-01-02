def min_cuts(days: int) -> int:
    # Wrong on purpose: cuts one share for each day and never takes a piece back as change.
    return days - 1
