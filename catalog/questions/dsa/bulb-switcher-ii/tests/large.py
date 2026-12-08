"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_room(rng):
    # A large room with a moderate number of presses, drawn at random near the limits.
    return {"n": rng.int(900, 1000), "presses": rng.int(900, 1000)}


def max_room(rng):
    # The largest room with almost the largest press count.
    return {"n": 1000, "presses": 999}


def busy_room(rng):
    # A room of mid-size with the maximum press count.
    return {"n": rng.int(500, 899), "presses": 1000}
