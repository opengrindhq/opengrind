"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_points(rng):
    # 1000 distinct random points across the whole allowed square.
    seen = set()
    points = []
    while len(points) < 1000:
        point = (rng.int(-1_000_000, 1_000_000), rng.int(-1_000_000, 1_000_000))
        if point not in seen:
            seen.add(point)
            points.append([point[0], point[1]])
    return {"points": points}


def line_points(rng):
    # 1000 points on one horizontal line, evenly spaced across almost the whole range.
    return {"points": [[i * 2000 - 1_000_000, 0] for i in range(1000)]}


def grid_points(rng):
    # A 32-wide grid of 1000 points, listed in shuffled order.
    points = [[(i % 32) * 62_500 - 1_000_000, (i // 32) * 62_500 - 1_000_000] for i in range(1000)]
    rng.shuffle(points)
    return {"points": points}
