"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000
TOP = 1_000_000_000


def random_row(rng):
    return {"nums": [rng.int(1, TOP) for _ in range(N)]}


def alternating_row(rng):
    # Huge values alternate with 1s, so every huge value must be cut into a very large number of pieces.
    return {"nums": [TOP if i % 2 == 0 else 1 for i in range(N)]}


def descending_row(rng):
    # Random values sorted from largest to smallest, so each one must be cut down to fit the value after it.
    return {"nums": sorted((rng.int(1, TOP) for _ in range(N)), reverse=True)}
