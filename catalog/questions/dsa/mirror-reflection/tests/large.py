"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def near_max_a(rng):
    # A room between 900 and 1000 wide, with a random point on the east wall.
    p = rng.int(900, 1000)
    return {"p": p, "q": rng.int(1, p)}


def near_max_b(rng):
    p = rng.int(900, 1000)
    return {"p": p, "q": rng.int(1, p)}
