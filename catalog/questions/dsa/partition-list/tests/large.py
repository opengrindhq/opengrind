"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 200


def random_list(rng):
    return {"head": [rng.int(-100, 100) for _ in range(N)], "x": rng.int(-200, 200)}


def alternating_list(rng):
    # Values of 100 and -100 in turn, cut at zero, so both groups are long.
    return {"head": [100 if i % 2 == 0 else -100 for i in range(N)], "x": 0}


def descending_list(rng):
    # Values fall from 100 to -99, so every cut point leaves a long run on each side.
    return {"head": [100 - i for i in range(N)], "x": rng.int(-99, 99)}
