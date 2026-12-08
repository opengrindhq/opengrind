"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def max_random_board(rng):
    return {"nums": [rng.int(0, 65535) for _ in range(1000)]}


def odd_random_board(rng):
    return {"nums": [rng.int(0, 65535) for _ in range(999)]}


def all_max_board(rng):
    return {"nums": [65535] * 1000}
