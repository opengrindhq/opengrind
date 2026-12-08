def can_visit_all_rooms(rooms):
    # Wrong on purpose: only the keys in room 0 are ever used.
    entered = {0} | set(rooms[0])
    return len(entered) == len(rooms)
