def max_events(events: list[list[int]]) -> int:
    used = set()
    attended = 0
    for start, end in sorted(events, key=lambda event: event[1]):
        if start not in used:
            used.add(start)
            attended += 1
    return attended
