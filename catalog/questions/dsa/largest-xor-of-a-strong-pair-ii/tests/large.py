"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def wide_random(rng):
    # 50,000 values spread over the whole range, most gaps too wide to pair.
    return {"nums": [rng.int(1, (1 << 20) - 1) for _ in range(50000)]}


def top_band(rng):
    # Every value in the top half of the range: any two values are within a factor of two, so every pair is strong.
    return {"nums": [rng.int(1 << 19, (1 << 20) - 1) for _ in range(50000)]}


def duplicates_heavy(rng):
    # 50,000 values from a small range, so most values repeat many times.
    return {"nums": [rng.int(1, 40) for _ in range(50000)]}
