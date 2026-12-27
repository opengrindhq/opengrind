def common_free_time(people: list[list[int]]) -> bool:
    # Wrong on purpose: each stretch counts as its own person, so one person's overlaps are counted twice.
    k = len(people)
    events = []
    for flat in people:
        for start, end in zip(flat[0::2], flat[1::2]):
            events.append((start, 1))
            events.append((end + 1, -1))
    ordered = sorted(events)
    free = 0
    for time, change in ordered:
        free += change
        if free == k:
            return True
    return False
