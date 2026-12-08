"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 13


def random_mix(rng):
    return {"nums": [rng.int(-9, 9) for _ in range(N)]}


def random_negatives(rng):
    return {"nums": [rng.int(-9, -1) for _ in range(N)]}


def random_signs(rng):
    # Non-zero values only: each is a random size from 1 to 9, with a random sign.
    return {"nums": [rng.int(1, 9) if rng.int(0, 1) == 0 else -rng.int(1, 9) for _ in range(N)]}
