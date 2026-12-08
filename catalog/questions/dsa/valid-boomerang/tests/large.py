"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_triangle(rng):
    # Three random points anywhere on the 0 to 100 grid. The input is fixed at three points.
    points = [[rng.int(0, 100), rng.int(0, 100)] for _ in range(3)]
    return {"points": points}
