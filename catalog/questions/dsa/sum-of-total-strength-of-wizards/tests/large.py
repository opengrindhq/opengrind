"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000
MAX_STRENGTH = 1_000_000_000


def random_strength(rng):
    return {"strength": [rng.int(1, MAX_STRENGTH) for _ in range(N)]}


def all_huge(rng):
    # Every product and sum is at the top of its range, so the answer must be reduced correctly.
    return {"strength": [MAX_STRENGTH] * N}


def rising_row(rng):
    # Strictly increasing, so every group's weakest member is its first wizard.
    return {"strength": [1 + i * 10_000 for i in range(N)]}
