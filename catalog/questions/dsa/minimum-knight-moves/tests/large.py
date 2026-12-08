"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_target(rng):
    # Any square with |x| + |y| at most 300.
    while True:
        x = rng.int(-300, 300)
        y = rng.int(-300, 300)
        if abs(x) + abs(y) <= 300:
            return {"x": x, "y": y}


def far_east(rng):
    # A square at least 200 to the right, still inside the limit.
    x = rng.int(200, 300)
    y = rng.int(-(300 - x), 300 - x)
    return {"x": x, "y": y}
