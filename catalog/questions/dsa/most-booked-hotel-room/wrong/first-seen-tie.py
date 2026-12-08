def most_booked_room(events: list[str]) -> str:
    # Wrong on purpose: keeps the first room that reaches the top tally, ignoring id order on ties.
    counts = {}
    for event in events:
        if event[0] == '+':
            room = event[1:]
            counts[room] = counts.get(room, 0) + 1
    best, best_count = None, 0
    for room, count in counts.items():
        if count > best_count:
            best, best_count = room, count
    return best
