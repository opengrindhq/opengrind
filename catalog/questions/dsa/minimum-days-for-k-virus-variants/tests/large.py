"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 30


def scattered_cloud(rng):
    pts = []
    while len(pts) < N:
        p = [rng.int(-10_000, 10_000), rng.int(-10_000, 10_000)]
        if p not in pts:
            pts.append(p)
    return {"points": pts, "k": 17}


def corner_cluster(rng):
    # Every start sits in one 21 by 21 corner box, at the coordinate limits.
    pts = []
    while len(pts) < N:
        p = [rng.int(-10_000, -9_980), rng.int(9_980, 10_000)]
        if p not in pts:
            pts.append(p)
    return {"points": pts, "k": 12}


def extreme_pair(rng):
    # Two starts at opposite limits, the rest anywhere.
    pts = [[-10_000, -10_000], [10_000, 10_000]]
    while len(pts) < N:
        p = [rng.int(-10_000, 10_000), rng.int(-10_000, 10_000)]
        if p not in pts:
            pts.append(p)
    return {"points": pts, "k": 2}
