def can_attend_all_meetings(intervals: list[list[int]]) -> bool:
    ordered = sorted(intervals)
    for i in range(1, len(ordered)):
        prev_end = ordered[i - 1][1]
        start = ordered[i][0]
        if start < prev_end:
            return False
    return True
