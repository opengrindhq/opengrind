"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_values(rng):
    return {"arr": [rng.int(1, 1_000_000) for _ in range(N)], "target": rng.int(0, 10_000_000)}


def all_limit(rng):
    # Every value at the limit: every range gives the limit, so the answer is the distance to it.
    return {"arr": [1_000_000] * N, "target": 0}


def high_bit(rng):
    # Every value is at least 2^19, so every value keeps the top bit and results stay large.
    return {"arr": [rng.int(524_288, 1_000_000) for _ in range(N)], "target": rng.int(0, 10_000_000)}
