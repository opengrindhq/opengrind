def min_rooms(intervals: list[list[int]]) -> int:
    meetings = sorted(intervals)
    room_ends = []  # for each room, the time it is next free
    for start, end in meetings:
        for r, free_at in enumerate(room_ends):
            if free_at <= start:
                room_ends[r] = end
                break
        else:
            room_ends.append(end)  # every room is busy: open a new one
    return len(room_ends)
