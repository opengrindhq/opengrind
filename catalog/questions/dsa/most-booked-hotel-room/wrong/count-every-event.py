def most_booked_room(events: list[str]) -> str:
    # Wrong on purpose: tallies releases as well as bookings.
    counts = {}
    for event in events:
        room = event[1:]
        counts[room] = counts.get(room, 0) + 1
    best = None
    for room, count in counts.items():
        if best is None or count > counts[best] or (count == counts[best] and room < best):
            best = room
    return best
