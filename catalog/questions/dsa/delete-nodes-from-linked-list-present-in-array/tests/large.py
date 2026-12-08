"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_head(rng):
    nums = [rng.int(1, 100_000) for _ in range(60_000)]
    head = [rng.int(1, 100_000) for _ in range(100_000)]
    return {"nums": nums, "head": head}


def alternating_ones(rng):
    # The list is 1, 2, 1, 2 and so on: 100,000 nodes, half of them removed.
    head = [1 if i % 2 == 0 else 2 for i in range(100_000)]
    return {"nums": [1], "head": head}


def half_range(rng):
    nums = list(range(1, 50_001))
    head = [rng.int(1, 100_000) for _ in range(100_000)]
    return {"nums": nums, "head": head}
