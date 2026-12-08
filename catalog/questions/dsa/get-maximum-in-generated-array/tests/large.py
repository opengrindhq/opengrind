"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def top_end(rng):
    # The largest allowed n.
    return {"n": 100}


def second_top(rng):
    return {"n": 99}


def random_tail(rng):
    return {"n": rng.int(80, 98)}
