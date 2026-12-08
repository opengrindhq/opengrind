"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments. Expected outputs are computed by the build, never written here."""


def chain_across(rng):
    circles = []
    for i in range(1000):
        radius = 1000000 + rng.int(0, 500)
        circles.append([1 + i * 1000000, 10 ** 9 - i * 1000000, radius])
    return {"x_corner": 10 ** 9, "y_corner": 10 ** 9, "circles": circles}


def scattered(rng):
    circles = []
    for _ in range(1000):
        circles.append([rng.int(1, 10 ** 9), rng.int(1, 10 ** 9), rng.int(1, 10 ** 6)])
    return {"x_corner": 10 ** 9, "y_corner": 10 ** 9, "circles": circles}


def clustered_middle(rng):
    circles = []
    for _ in range(1000):
        circles.append([rng.int(4 * 10 ** 8, 6 * 10 ** 8), rng.int(4 * 10 ** 8, 6 * 10 ** 8), rng.int(1, 3)])
    return {"x_corner": 10 ** 9, "y_corner": 10 ** 9, "circles": circles}
