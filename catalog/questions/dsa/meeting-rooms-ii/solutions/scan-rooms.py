def min_rooms(intervals: list[list[int]]) -> int:
    room_ends = []
    for start, end in sorted(intervals):
        for r in range(len(room_ends)):
            if room_ends[r] <= start:
                room_ends[r] = end
                break
        else:
            room_ends.append(end)
    return len(room_ends)
