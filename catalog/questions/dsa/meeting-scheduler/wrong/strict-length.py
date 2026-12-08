def meeting_scheduler(slots1: list[list[int]], slots2: list[list[int]], duration: int) -> list[int]:
    # Wrong on purpose: an overlap must be strictly longer than the meeting.
    a = sorted(slots1)
    b = sorted(slots2)
    i = j = 0
    while i < len(a) and j < len(b):
        lo = max(a[i][0], b[j][0])
        hi = min(a[i][1], b[j][1])
        if hi - lo > duration:
            return [lo, lo + duration]
        if a[i][1] < b[j][1]:
            i += 1
        else:
            j += 1
    return []
