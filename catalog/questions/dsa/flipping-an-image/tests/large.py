"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 20


def random_image(rng):
    return {"image": [[rng.int(0, 1) for _ in range(N)] for _ in range(N)]}


def all_ones(rng):
    return {"image": [[1] * N for _ in range(N)]}


def checkerboard(rng):
    return {"image": [[(i + j) % 2 for j in range(N)] for i in range(N)]}
