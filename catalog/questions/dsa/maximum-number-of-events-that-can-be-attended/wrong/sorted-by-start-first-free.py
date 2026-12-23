def max_events(events: list[list[int]]) -> int:
    by_start = sorted(events, key=lambda event: event[0])
    used = set()
    attended = 0
    for start, end in by_start:
        day = start
        while day <= end and day in used:
            day += 1
        if day <= end:
            used.add(day)
            attended += 1
    return attended
