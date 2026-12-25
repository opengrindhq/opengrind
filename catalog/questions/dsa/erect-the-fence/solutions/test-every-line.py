def outer_trees(trees):
    pts = [tuple(t) for t in trees]
    if len(pts) == 1:
        return [list(pts[0])]

    fence = []
    for p in pts:
        for q in pts:
            if q == p:
                continue
            dx, dy = q[0] - p[0], q[1] - p[1]
            # Above 0: r is left of the line from p to q. Below 0: right of it. 0: on it.
            sides = [dx * (r[1] - p[1]) - dy * (r[0] - p[0]) for r in pts]
            lowest, highest = min(sides), max(sides)
            # p is on the fence if no two trees are on opposite sides of the line.
            if lowest >= 0 or highest <= 0:
                fence.append(list(p))
                break
    return fence
