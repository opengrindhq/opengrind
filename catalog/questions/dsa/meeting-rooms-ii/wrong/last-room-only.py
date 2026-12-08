def min_rooms(intervals: list[list[int]]) -> int:
    # Wrong on purpose: a meeting may reuse only the room that the meeting before it used.
    rooms = []
    last = None
    for s, e in sorted(intervals):
        if last is not None and rooms[last] <= s:
            rooms[last] = e
        else:
            rooms.append(e)
            last = len(rooms) - 1
    return len(rooms)
