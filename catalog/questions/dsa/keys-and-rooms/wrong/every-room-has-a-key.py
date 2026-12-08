def can_visit_all_rooms(rooms):
    # Wrong on purpose: if the keys together name every room, call it reachable.
    named = set()
    for keys in rooms:
        named.update(keys)
    return len(named) == len(rooms)
