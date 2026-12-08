def can_visit_all_rooms(rooms):
    entered = {0}
    stack = [0]
    while stack:
        room = stack.pop()
        for key in rooms[room]:
            if key not in entered:
                entered.add(key)
                stack.append(key)
    return len(entered) == len(rooms)
