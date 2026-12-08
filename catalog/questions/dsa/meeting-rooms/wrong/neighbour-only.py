def can_attend_all_meetings(intervals: list[list[int]]) -> bool:
    # Wrong on purpose: only compares each meeting with the next one in the list, unsorted.
    for i in range(len(intervals) - 1):
        a, b = intervals[i], intervals[i + 1]
        if a[0] < b[1] and b[0] < a[1]:
            return False
    return True
