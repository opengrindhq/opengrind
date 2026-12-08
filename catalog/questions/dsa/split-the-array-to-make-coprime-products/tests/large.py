"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 10_000


def random_values(rng):
    return {"nums": [rng.int(1, 1_000_000) for _ in range(N)]}


def all_even(rng):
    # Every value is even, so every cut leaves a 2 on both sides.
    return {"nums": [2 * rng.int(1, 500_000) for _ in range(N)]}


def big_odd(rng):
    # Odd values from 500,001 to 999,999: most have a large prime factor, which makes factoring the slow part.
    return {"nums": [2 * rng.int(250_000, 499_999) + 1 for _ in range(N)]}
