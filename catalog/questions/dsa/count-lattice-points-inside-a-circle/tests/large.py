"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_circles(rng):
    circles = []
    for _ in range(200):
        x = rng.int(1, 100)
        y = rng.int(1, 100)
        circles.append([x, y, rng.int(1, min(x, y))])
    return {"circles": circles}


def max_circles(rng):
    return {"circles": [[100, 100, 100] for _ in range(200)]}


def cluster_circles(rng):
    circles = []
    for _ in range(200):
        x = rng.int(50, 100)
        y = rng.int(50, 100)
        low = max(1, min(x, y) - 20)
        circles.append([x, y, rng.int(low, min(x, y))])
    return {"circles": circles}
