"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

COUNT = 100_000


def random_values(rng):
    nums = [rng.int(1, 100_000) for _ in range(COUNT)]
    return {"nums": nums, "target": rng.int(1, 1_000_000_000)}


def all_ones(rng):
    return {"nums": [1] * COUNT, "target": 1_000_000_000}


def heavy_values(rng):
    # Values near the top of the range, so no short run reaches the target.
    nums = [rng.int(99_990, 100_000) for _ in range(COUNT)]
    return {"nums": nums, "target": 1_000_000_000}
