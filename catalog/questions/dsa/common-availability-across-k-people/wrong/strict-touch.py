def common_free_time(people: list[list[int]]) -> bool:
    # Wrong on purpose: treats closed stretches as open, so a shared end point never counts as a meeting.
    k = len(people)
    events = []
    for flat in people:
        spans = sorted(zip(flat[0::2], flat[1::2]))
        merged = []
        for start, end in spans:
            if merged and start < merged[-1][1]:
                merged[-1][1] = max(merged[-1][1], end)
            else:
                merged.append([start, end])
        for start, end in merged:
            events.append((start, 1))
            events.append((end, -1))
    # At the same time, an end sorts before a start.
    ordered = sorted(events)
    free = 0
    for time, change in ordered:
        free += change
        if free == k:
            return True
    return False
