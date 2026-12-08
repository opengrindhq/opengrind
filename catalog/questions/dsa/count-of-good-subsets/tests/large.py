"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_small(rng):
    return {"nums": [rng.int(1, 30) for _ in range(N)]}


def all_twos(rng):
    # One value repeated: each copy is its own choice, so the count grows with the copies.
    return {"nums": [2] * N}


def mostly_ones(rng):
    # About one value in seven is 1; the rest are random values up to 30.
    return {"nums": [1 if i % 7 == 0 else rng.int(1, 30) for i in range(N)]}
