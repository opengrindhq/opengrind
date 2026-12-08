"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_bits(rng):
    return {"nums": [rng.int(0, 1) for _ in range(N)]}


def alternating(rng):
    return {"nums": [i % 2 for i in range(N)]}


def all_zeros(rng):
    return {"nums": [0] * N}
