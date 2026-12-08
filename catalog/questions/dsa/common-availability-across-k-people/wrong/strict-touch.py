def common_free_time(people: list[list[int]]) -> bool:
    # Wrong on purpose: treats closed stretches as open, so a shared end point never counts as a meeting.
    k = len(people)
    events = []
    for flat in people:
        spans = sorted(zip(flat[0::2], flat[1::2]))
        merged = []
        for s, e in spans:
            if merged and s < merged[-1][1]:
                merged[-1][1] = max(merged[-1][1], e)
            else:
                merged.append([s, e])
        for s, e in merged:
            events.append((s, 1))
            events.append((e, -1))
    # At the same time, an end sorts before a start.
    events.sort(key=lambda ev: (ev[0], ev[1]))
    cur = 0
    for _, d in events:
        cur += d
        if cur == k:
            return True
    return False
