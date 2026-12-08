def shortest_distance(master):
    # Directions: name, row change, column change, and the name of the reverse direction.
    dirs = [("U", -1, 0, "D"), ("R", 0, 1, "L"), ("D", 1, 0, "U"), ("L", 0, -1, "R")]
    open_cells = {(0, 0)}
    blocked = set()
    targets = []
    if master.is_target():
        targets.append((0, 0))
    stack = [[0, 0, 0]]  # row, col, next direction to try
    back = []  # the move that returns to the parent of each cell on the stack, except the first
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
        if cell in open_cells or cell in blocked:
            continue
        if master.can_move(name):
            master.move(name)
            open_cells.add(cell)
            if master.is_target():
                targets.append(cell)
            stack.append([cell[0], cell[1], 0])
            back.append(reverse)
        else:
            blocked.add(cell)
    if not targets:
        return -1
    # Breadth-first search over the recorded map, from the start.
    dist = {(0, 0): 0}
    queue = [(0, 0)]
    for r, c in queue:
        for _, dr, dc, _ in dirs:
            nxt = (r + dr, c + dc)
            if nxt in open_cells and nxt not in dist:
                dist[nxt] = dist[(r, c)] + 1
                queue.append(nxt)
    return dist.get(targets[0], -1)
