def closest_room(rooms: list[list[int]], queries: list[list[int]]) -> list[int]:
    # Wrong on purpose: only rooms with an id at or above the preferred one are looked at.
    by_id = sorted(rooms)
    answers = []
    for preferred, need in queries:
        best = -1
        for room_id, size in by_id:
            if room_id >= preferred and size >= need:
                best = room_id
                break
        answers.append(best)
    return answers
