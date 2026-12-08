def shortest_distance(master):
    # Walks depth first and returns the number of moves at the first time the target is reached.
    dirs = [("U", -1, 0, "D"), ("R", 0, 1, "L"), ("D", 1, 0, "U"), ("L", 0, -1, "R")]
    if master.is_target():
        return 0
    seen = {(0, 0)}
    stack = [[0, 0, 0]]
    back = []
    while stack:
        frame = stack[-1]
        if frame[2] == 4:
            stack.pop()
            if back:
                master.move(back.pop())
            continue
        name, dr, dc, reverse = dirs[frame[2]]
        frame[2] += 1
        cell = (frame[0] + dr, frame[1] + dc)
        if cell in seen:
            continue
        seen.add(cell)
        if master.can_move(name):
            master.move(name)
            if master.is_target():
                return len(stack)
            stack.append([cell[0], cell[1], 0])
            back.append(reverse)
    return -1
