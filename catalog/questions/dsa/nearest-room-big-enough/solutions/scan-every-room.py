def closest_room(rooms: list[list[int]], queries: list[list[int]]) -> list[int]:
    answers = []
    for preferred, need in queries:
        best = None
        for room_id, size in rooms:
            if size >= need:
                key = (abs(room_id - preferred), room_id)
                if best is None or key < best:
                    best = key
        answer = -1 if best is None else best[1]
        answers.append(answer)
    return answers
