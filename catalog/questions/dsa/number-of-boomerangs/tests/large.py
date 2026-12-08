"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_small(rng):
    seen, points = set(), []
    while len(points) < 40:
        p = (rng.int(-6, 6), rng.int(-6, 6))
        if p not in seen:
            seen.add(p)
            points.append([p[0], p[1]])
    return {"points": points}


def random_medium(rng):
    seen, points = set(), []
    while len(points) < 120:
        p = (rng.int(-30, 30), rng.int(-30, 30))
        if p not in seen:
            seen.add(p)
            points.append([p[0], p[1]])
    return {"points": points}


def max_random(rng):
    # 500 distinct points spread across the whole allowed square.
    seen, points = set(), []
    while len(points) < 500:
        p = (rng.int(-10_000, 10_000), rng.int(-10_000, 10_000))
        if p not in seen:
            seen.add(p)
            points.append([p[0], p[1]])
    return {"points": points}


def max_grid(rng):
    # 500 points on a 25 by 20 lattice: many equal distances, so many boomerangs.
    points = [[-10_000 + 800 * i, -10_000 + 1_000 * j] for i in range(25) for j in range(20)]
    rng.shuffle(points)
    return {"points": points}


def max_line(rng):
    # 500 points in a row, one step apart from the next, at the coordinate limits.
    points = [[-10_000 + 40 * i, 0] for i in range(500)]
    rng.shuffle(points)
    return {"points": points}
