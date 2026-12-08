"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_row(rng):
    return {"nums": [rng.int(1, 1_000_000) for _ in range(N)]}


def same_prime_row(rng):
    # One prime near the top of the range, repeated: finding its smallest factor takes a full square-root scan.
    return {"nums": [999_983] * N}


def even_row(rng):
    # Even values only: every element that needs dropping goes straight to 2.
    return {"nums": [2 * rng.int(1, 500_000) for _ in range(N)]}
