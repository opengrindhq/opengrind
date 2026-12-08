def min_cost(master):
    deltas = {"U": (-1, 0, "D"), "D": (1, 0, "U"), "L": (0, -1, "R"), "R": (0, 1, "L")}
    cost = {(0, 0): 0}
    target = []

    def explore(x, y):
        if master.is_target():
            target.append((x, y))
        for d, (dx, dy, back) in deltas.items():
            n = (x + dx, y + dy)
            if n not in cost and master.can_move(d):
                cost[n] = master.move(d)
                explore(n[0], n[1])
                master.move(back)

    explore(0, 0)
    if not target:
        return -1
    dist = {(0, 0): 0}
    queue = [(0, 0)]
    for x, y in queue:
        for dx, dy, _ in deltas.values():
            n = (x + dx, y + dy)
            if n in cost and dist[(x, y)] + cost[n] < dist.get(n, float("inf")):
                dist[n] = dist[(x, y)] + cost[n]
                queue.append(n)
    return dist.get(target[0], -1)
