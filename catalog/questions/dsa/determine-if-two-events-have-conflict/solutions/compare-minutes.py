def have_conflict(event1: list[str], event2: list[str]) -> bool:
    def minutes(time: str) -> int:
        hour, minute = int(time[:2]), int(time[3:])
        count = hour * 60 + minute
        return count

    start1, end1 = minutes(event1[0]), minutes(event1[1])
    start2, end2 = minutes(event2[0]), minutes(event2[1])
    # The second event may lie wholly before the first, or wholly after it. Meeting at one moment is a clash, so equal times pass.
    not_before = start1 <= end2
    not_after = start2 <= end1
    return not_before and not_after
