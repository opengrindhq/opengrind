"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

LIMIT = 10_000


def _square(rng):
    # A square with side vector (a, b) and its perpendicular (-b, a), placed so every corner stays in range.
    a = rng.int(1, 3000)
    b = rng.int(0, 3000)
    x = rng.int(-LIMIT + b, LIMIT - a)
    y = rng.int(-LIMIT, LIMIT - a - b)
    return [[x, y], [x + a, y + b], [x + a - b, y + a + b], [x - b, y + a]]


def rotated_square(rng):
    # A square at a random angle and position, with its corners in random order.
    pts = _square(rng)
    rng.shuffle(pts)
    return {"p1": pts[0], "p2": pts[1], "p3": pts[2], "p4": pts[3]}


def near_square(rng):
    # The same square with one corner moved by one step: the sides no longer match.
    pts = _square(rng)
    last = pts[3]
    last[0] = last[0] + 1 if last[0] < LIMIT else last[0] - 1
    rng.shuffle(pts)
    return {"p1": pts[0], "p2": pts[1], "p3": pts[2], "p4": pts[3]}


def random_points(rng):
    pts = [[rng.int(-LIMIT, LIMIT), rng.int(-LIMIT, LIMIT)] for _ in range(4)]
    return {"p1": pts[0], "p2": pts[1], "p3": pts[2], "p4": pts[3]}
