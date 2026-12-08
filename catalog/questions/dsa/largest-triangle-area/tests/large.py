"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

POOL = [[x, y] for x in range(-50, 51) for y in range(-50, 51)]
EDGE = [p for p in POOL if abs(p[0]) == 50 or abs(p[1]) == 50]
LEFT = [p for p in POOL if p[0] <= -40]
RIGHT = [p for p in POOL if p[0] >= 40]


def random_cloud(rng):
    return {"points": rng.sample(POOL, 50)}


def edge_ring(rng):
    # Points only on the border of the grid, so the best triangle has to reach across it.
    return {"points": rng.sample(EDGE, 50)}


def two_clusters(rng):
    # Two far-apart groups: the best triangle takes one point from one side and two from the other.
    return {"points": rng.sample(LEFT, 25) + rng.sample(RIGHT, 25)}
