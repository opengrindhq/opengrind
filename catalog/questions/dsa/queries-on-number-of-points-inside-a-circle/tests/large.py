"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 500


def random_field(rng):
    points = [[rng.int(0, 500), rng.int(0, 500)] for _ in range(N)]
    queries = [[rng.int(0, 500), rng.int(0, 500), rng.int(1, 500)] for _ in range(N)]
    return {"points": points, "queries": queries}


def repeated_spots(rng):
    # Only five distinct spots, so most points are copies and every spot is counted many times over.
    spots = [[rng.int(0, 500), rng.int(0, 500)] for _ in range(5)]
    points = [list(spots[rng.int(0, 4)]) for _ in range(N)]
    queries = [[rng.int(0, 500), rng.int(0, 500), rng.int(1, 60)] for _ in range(N)]
    return {"points": points, "queries": queries}


def limits(rng):
    # Points on the grid's edge lines, and circles that are either tiny or almost as big as the grid.
    edge = [0, 500]
    points = []
    for _ in range(N):
        x = edge[rng.int(0, 1)] if rng.int(0, 1) else rng.int(0, 500)
        points.append([x, rng.int(0, 500)])
    queries = []
    for _ in range(N):
        radius = rng.int(499, 500) if rng.int(0, 1) else 1
        queries.append([rng.int(0, 500), rng.int(0, 500), radius])
    return {"points": points, "queries": queries}
