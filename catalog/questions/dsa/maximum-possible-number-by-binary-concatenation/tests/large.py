"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_triple(rng):
    return {"nums": [rng.int(1, 127) for _ in range(3)]}


def high_triple(rng):
    # Numbers from the upper half of the range, so every binary form has seven digits.
    return {"nums": [rng.int(64, 127) for _ in range(3)]}
