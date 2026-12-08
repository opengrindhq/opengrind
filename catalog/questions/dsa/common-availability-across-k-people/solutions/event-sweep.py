def common_free_time(people: list[list[int]]) -> bool:
    k = len(people)
    events = []
    for flat in people:
        spans = sorted(zip(flat[0::2], flat[1::2]))
        merged = []
        for s, e in spans:
            if merged and s <= merged[-1][1]:
                merged[-1][1] = max(merged[-1][1], e)
            else:
                merged.append([s, e])
        for s, e in merged:
            events.append((s, 1))
            # An end is closed, so the stretch stops counting just after e.
            events.append((e + 1, -1))
    events.sort()
    cur = 0
    for _, d in events:
        cur += d
        if cur == k:
            return True
    return False
