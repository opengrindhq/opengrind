def min_cost(master):
    moves = [(-1, 0, "U", "D"), (1, 0, "D", "U"), (0, -1, "L", "R"), (0, 1, "R", "L")]
    cost = {(0, 0): 0}
    seen = {(0, 0)}
    target = (0, 0) if master.is_target() else None
    stack = [[0, 0, 0, None]]
    while stack:
        frame = stack[-1]
        x, y, k, back = frame
        if k == 4:
            stack.pop()
            if back is not None:
                master.move(back)
            continue
        frame[2] += 1
        dx, dy, d, undo = moves[k]
        cell = (x + dx, y + dy)
        if cell in seen:
            continue
        seen.add(cell)
        if master.can_move(d):
            cost[cell] = master.move(d)
            if master.is_target():
                target = cell
            stack.append([cell[0], cell[1], 0, undo])
    if target is None:
        return -1
    # Sweep the mapped cells again and again until a full sweep lowers nothing.
    dist = {(0, 0): 0}
    changed = True
    while changed:
        changed = False
        for (x, y), best in list(dist.items()):
            for dx, dy, _, _ in moves:
                cell = (x + dx, y + dy)
                if cell in cost and best + cost[cell] < dist.get(cell, float("inf")):
                    dist[cell] = best + cost[cell]
                    changed = True
    return dist.get(target, -1)
