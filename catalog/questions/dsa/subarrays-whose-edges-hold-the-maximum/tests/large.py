"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_values(rng):
    return {"nums": [rng.int(1, 1_000_000_000) for _ in range(N)]}


def all_big(rng):
    # Every element is the largest value, so every subarray counts.
    return {"nums": [1_000_000_000] * N}


def alternating_big(rng):
    # Large values at the even positions and ones in between, so equal large values see each other.
    return {"nums": [1_000_000_000 if i % 2 == 0 else 1 for i in range(N)]}
