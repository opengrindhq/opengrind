"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_large(rng):
    return {"nums": [rng.int(1, 1_000_000) for _ in range(N)], "target": rng.int(1, 1_000_000)}


def all_ones(rng):
    return {"nums": [1] * N, "target": 2}


def rising_large(rng):
    # Values rise by 10 from 1 up to just under the value limit.
    return {"nums": [1 + 10 * i for i in range(N)], "target": 1_000_000}
