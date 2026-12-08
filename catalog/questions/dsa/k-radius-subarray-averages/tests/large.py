"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000
MAX_VALUE = 100_000


def small_radius(rng):
    nums = [rng.int(0, MAX_VALUE) for _ in range(N)]
    return {"nums": nums, "k": rng.int(0, 40)}


def wide_radius(rng):
    nums = [rng.int(0, MAX_VALUE) for _ in range(N)]
    return {"nums": nums, "k": rng.int(30_000, 49_999)}


def full_overflow(rng):
    # Every value at the limit, so each window of 22,001 values sums to about 2.2 billion.
    return {"nums": [MAX_VALUE] * N, "k": 11_000}


def no_window(rng):
    # The radius is at least half the list, so no index has a full window on both sides.
    nums = [rng.int(0, MAX_VALUE) for _ in range(N)]
    return {"nums": nums, "k": rng.int(50_000, MAX_VALUE)}
