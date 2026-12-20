def can_attend_all_meetings(intervals: list[list[int]]) -> bool:
    for i in range(len(intervals)):
        for j in range(i + 1, len(intervals)):
            a, b = intervals[i], intervals[j]
            # Both meetings are running from the later start to the earlier end, if that stretch is not empty.
            later_start = max(a[0], b[0])
            earlier_end = min(a[1], b[1])
            if later_start < earlier_end:
                return False
    return True
