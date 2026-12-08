def can_visit_all_rooms(rooms):
    entered = {0}
    changed = True
    while changed:
        changed = False
        for room in range(len(rooms)):
            if room in entered:
                for key in rooms[room]:
                    if key not in entered:
                        entered.add(key)
                        changed = True
    return len(entered) == len(rooms)
