"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000
TARGET = 100_000


def sparse_coins(rng):
    # Scattered coins of any size: small ones are common, so only a few coins need adding.
    return {"coins": [rng.int(1, TARGET) for _ in range(N)], "target": TARGET}


def high_coins(rng):
    # No coin is small, so the first additions are many.
    return {"coins": [rng.int(50_000, TARGET) for _ in range(N)], "target": TARGET}


def paired_coins(rng):
    # Every value from 1 to 50,000 appears twice, in order.
    return {"coins": [1 + i // 2 for i in range(N)], "target": TARGET}
