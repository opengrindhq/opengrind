"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_cloud(rng):
    # A hundred thousand points scattered over the whole grid, with a random wedge width and spot.
    points = [[rng.int(0, 100), rng.int(0, 100)] for _ in range(100000)]
    return {"points": points, "angle": rng.int(0, 359), "location": [rng.int(0, 100), rng.int(0, 100)]}


def same_rays(rng):
    # Every point lies on one of ten rays from the centre, so many points share each direction.
    rays = [[1, 0], [1, 1], [0, 1], [-1, 1], [-1, 0], [-1, -1], [0, -1], [1, -1], [2, 1], [1, 3]]
    points = []
    for _ in range(100000):
        dx, dy = rays[rng.int(0, len(rays) - 1)]
        k = rng.int(1, 16)
        points.append([50 + k * dx, 50 + k * dy])
    return {"points": points, "angle": 0, "location": [50, 50]}


def wrap_cluster(rng):
    # Every point is due east of the spot, just above or just below the line, so the best wedge straddles east.
    points = []
    for _ in range(100000):
        if rng.int(0, 1) == 0:
            points.append([100, rng.int(51, 100)])
        else:
            points.append([100, rng.int(0, 49)])
    return {"points": points, "angle": 40, "location": [50, 50]}
