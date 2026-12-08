import heapq


def min_cost(master):
    moves = [(-1, 0, "U", "D"), (1, 0, "D", "U"), (0, -1, "L", "R"), (0, 1, "R", "L")]
    cost = {(0, 0): 0}
    seen = {(0, 0)}
    target = (0, 0) if master.is_target() else None
    # Map every open cell with an explicit stack. Each frame remembers the direction that steps back out.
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
    dist = {(0, 0): 0}
    heap = [(0, (0, 0))]
    while heap:
        best, cell = heapq.heappop(heap)
        if best > dist[cell]:
            continue
        for dx, dy, _, _ in moves:
            nxt = (cell[0] + dx, cell[1] + dy)
            if nxt in cost and best + cost[nxt] < dist.get(nxt, float("inf")):
                dist[nxt] = best + cost[nxt]
                heapq.heappush(heap, (dist[nxt], nxt))
    return dist.get(target, -1)
