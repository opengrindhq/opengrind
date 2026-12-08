"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 1000


def random_plants(rng):
    plants = [rng.int(1, 1_000_000) for _ in range(N)]
    return {"plants": plants, "capacity": rng.int(max(plants), 1_000_000_000)}


def tight_capacity(rng):
    # The can is only as big as the thirstiest plant, so most plants need a refill.
    plants = [rng.int(1, 1_000) for _ in range(N)]
    return {"plants": plants, "capacity": max(plants)}


def full_capacity(rng):
    # Every plant needs the whole can: a refill before each plant after the first.
    return {"plants": [1_000_000] * N, "capacity": 1_000_000}
