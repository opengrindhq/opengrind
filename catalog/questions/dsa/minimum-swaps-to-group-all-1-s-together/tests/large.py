"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_bits(rng):
    return {"data": [rng.int(0, 1) for _ in range(N)]}


def half_zeros_half_ones(rng):
    # All the 1s already sit at the end, so the answer is 0 but a window check must still reach them.
    return {"data": [0] * (N // 2) + [1] * (N // 2)}


def alternating_large(rng):
    return {"data": [i % 2 for i in range(N)]}
