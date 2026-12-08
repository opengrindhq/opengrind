"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 10_000


def random_small(rng):
    return {"nums": [rng.int(0, 255) for _ in range(12)]}


def random_max(rng):
    # Values come from the full range, so the columns are mixed and no single column gives the answer.
    return {"nums": [rng.int(0, 1_000_000_000) for _ in range(N)]}


def alternating_max(rng):
    # Zeros and 10^9 take turns, so every pair from the two groups differs in all of 10^9's one bits.
    return {"nums": [1_000_000_000 if i % 2 else 0 for i in range(N)]}


def all_max_equal(rng):
    # Every number is 10^9, so no pair differs at all.
    return {"nums": [1_000_000_000] * N}
