def row_of_points(rng):
    # 500 points in a straight row: no square can use three of them.
    return {"xs": list(range(500)), "ys": [0] * 500}


def lattice_block(rng):
    # A 22 by 22 block of points, shuffled so the input order carries no hint.
    pts = [(x, y) for x in range(22) for y in range(22)]
    rng.shuffle(pts)
    return {"xs": [p[0] for p in pts], "ys": [p[1] for p in pts]}


def random_points(rng):
    # 500 distinct points picked from a 61 by 61 block around the origin.
    population = [(x, y) for x in range(-30, 31) for y in range(-30, 31)]
    pts = rng.sample(population, 500)
    return {"xs": [p[0] for p in pts], "ys": [p[1] for p in pts]}
