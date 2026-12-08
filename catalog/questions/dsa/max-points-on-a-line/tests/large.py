"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def on_one_line(rng):
    points = [[x, 3 * x + 7] for x in range(-150, 150)]
    rng.shuffle(points)
    return {"points": points}


def random_points(rng):
    seen = set()
    points = []
    while len(points) < 300:
        p = (rng.int(-10_000, 10_000), rng.int(-10_000, 10_000))
        if p not in seen:
            seen.add(p)
            points.append([p[0], p[1]])
    return {"points": points}


def grid_points(rng):
    points = [[x, y] for x in range(15) for y in range(20)]
    rng.shuffle(points)
    return {"points": points}
