"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_values(rng):
    return {"nums": [rng.int(0, 1_000_000_000) for _ in range(N)]}


def stairs(rng):
    # Every value is larger than the one before it, so each position finds its answer late in the list.
    return {"nums": [i * 10_000 for i in range(N)]}


def few_values(rng):
    # Only 21 different values, so ties are everywhere and must never count as larger.
    return {"nums": [rng.int(0, 20) for _ in range(N)]}
