# Generators for the large tests. Each takes the harness rng and returns the arguments by name.


def boundary(side):
    pts = []
    for x in range(side + 1):
        pts.append([x, 0])
        pts.append([x, side])
    for y in range(1, side):
        pts.append([0, y])
        pts.append([side, y])
    return pts


def big_random(rng):
    side = 1000
    k = rng.int(2, 12)
    points = rng.sample(boundary(side), 12)
    return {"side": side, "points": points, "k": k}


def big_spread(rng):
    # Twelve points spread evenly along the bottom edge.
    points = [[i * 1000 // 11, 0] for i in range(12)]
    return {"side": 1000, "points": points, "k": 6}


def big_extreme(rng):
    # Corners plus points along the edges, so the widest gaps and largest coordinates both appear.
    points = [[0, 0], [1000, 1000], [0, 1000], [1000, 0]]
    for i in range(1, 8):
        if i % 2 == 1:
            points.append([125 * i, 0])
        else:
            points.append([0, 125 * i])
    points.append([1000, 500])
    return {"side": 1000, "points": points, "k": 5}
