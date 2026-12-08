"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

LENGTH = 30


def random_row(rng):
    return {"head": [rng.int(0, 100) for _ in range(LENGTH)], "n": rng.int(1, LENGTH)}


def max_remove_head(rng):
    # The node to remove is the first one, in a list at the largest size.
    return {"head": [rng.int(0, 100) for _ in range(LENGTH)], "n": LENGTH}


def max_remove_last(rng):
    # Only the two limit values, with the last node as the one to remove.
    return {"head": [100 if rng.int(0, 1) == 0 else 0 for _ in range(LENGTH)], "n": 1}
