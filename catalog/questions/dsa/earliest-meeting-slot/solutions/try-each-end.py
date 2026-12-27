def earliest_slot(intervals: list[list[int]], duration: int) -> int:
    candidates = [0]  # the earliest fit starts at 0 or where a meeting ends
    for start, end in intervals:
        candidates.append(end)
    candidates.sort()
    for candidate in candidates:
        finish = candidate + duration
        if finish > 1440:
            break  # later starts run past midnight too
        fits = True
        for start, end in intervals:
            if start < finish and candidate < end:  # the two share some time
                fits = False
                break
        if fits:
            return candidate
    return -1
