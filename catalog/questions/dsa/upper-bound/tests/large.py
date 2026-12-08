"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
The expected answers are computed by the build, never written here."""

N = 100_000


def sorted_random(rng):
    nums = sorted(rng.int(-100_000, 100_000) for _ in range(N))
    return {"nums": nums, "x": rng.int(-100_000, 100_000)}


def sorted_distinct(rng):
    return {"nums": list(range(-50_000, 50_000)), "x": rng.int(-50_000, 50_000)}


def all_same(rng):
    return {"nums": [42] * N, "x": rng.int(0, 100)}
