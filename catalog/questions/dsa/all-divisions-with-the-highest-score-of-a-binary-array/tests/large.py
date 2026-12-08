"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_bits(rng):
    return {"nums": [rng.int(0, 1) for _ in range(N)]}


def ones_then_zeros(rng):
    # The best split is at both ends, which ties.
    return {"nums": [1] * (N // 2) + [0] * (N // 2)}


def zeros_then_ones(rng):
    # The best split sits in the middle, and only there.
    return {"nums": [0] * (N // 2) + [1] * (N // 2)}
