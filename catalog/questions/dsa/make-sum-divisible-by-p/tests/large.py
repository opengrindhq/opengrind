"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_large(rng):
    # Random values across the whole range with a large modulus.
    return {"nums": [rng.int(1, 1_000_000_000) for _ in range(N)], "p": rng.int(2, 1_000_000_000)}


def small_modulus(rng):
    # Random values with a small modulus, so a short run usually exists and must be found exactly.
    return {"nums": [rng.int(1, 1_000_000_000) for _ in range(N)], "p": rng.int(2, 1000)}


def max_values(rng):
    # Every value at the limit, so the total is far past 32 bits, with a prime modulus near the limit.
    return {"nums": [1_000_000_000] * N, "p": 999_999_937}
