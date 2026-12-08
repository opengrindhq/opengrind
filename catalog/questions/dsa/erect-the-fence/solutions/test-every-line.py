def outer_trees(trees):
    pts = [tuple(t) for t in trees]
    if len(pts) == 1:
        return [list(pts[0])]

    def cross(o, a, b):
        return (a[0] - o[0]) * (b[1] - o[1]) - (a[1] - o[1]) * (b[0] - o[0])

    fence = []
    for p in pts:
        for q in pts:
            if q == p:
                continue
            sides = [cross(p, q, r) for r in pts]
            # p is on the fence if the line through p and q leaves every tree on one closed side.
            if min(sides) >= 0 or max(sides) <= 0:
                fence.append(list(p))
                break
    return fence
