"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def max_random(rng):
    nums = [rng.int(1, 1_000_000_000) for _ in range(100_000)]
    return {"nums": nums, "k": rng.int(1, 50_000)}


def max_k(rng):
    # k at the most the constraint allows: every other house is needed.
    nums = [rng.int(1, 1_000_000_000) for _ in range(100_000)]
    return {"nums": nums, "k": 50_000}


def max_uniform(rng):
    return {"nums": [1_000_000_000] * 100_000, "k": 50_000}


def max_increasing(rng):
    nums = [10_000 * i + 1 for i in range(100_000)]
    return {"nums": nums, "k": 25_000}
