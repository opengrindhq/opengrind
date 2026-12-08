"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 30


def all_ones(rng):
    return {"head": [1] * N}


def random_bits(rng):
    return {"head": [rng.int(0, 1) for _ in range(N)]}


def lone_high_bit(rng):
    # A single one at the head, then zeros: the largest place value in the list.
    return {"head": [1] + [0] * (N - 1)}
