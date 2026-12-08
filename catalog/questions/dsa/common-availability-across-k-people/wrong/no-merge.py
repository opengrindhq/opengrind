def common_free_time(people: list[list[int]]) -> bool:
    # Wrong on purpose: each stretch counts as its own person, so one person's overlaps are counted twice.
    k = len(people)
    events = []
    for flat in people:
        for s, e in zip(flat[0::2], flat[1::2]):
            events.append((s, 1))
            events.append((e + 1, -1))
    events.sort()
    cur = 0
    for _, d in events:
        cur += d
        if cur == k:
            return True
    return False
