"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""


def all_same(rng):
    # Every number is the same and k is large enough to spread them over 100,001 values.
    return {"nums": [10 ** 9] * 100000, "k": 50000}


def small_range(rng):
    # Many repeats from a narrow band of values, with a small k that leaves little room to spread them.
    return {"nums": [rng.int(1, 50000) for _ in range(100000)], "k": rng.int(0, 20)}


def full_range(rng):
    # Random values across the whole range with k at its limit.
    return {"nums": [rng.int(1, 10 ** 9) for _ in range(100000)], "k": 10 ** 9}
