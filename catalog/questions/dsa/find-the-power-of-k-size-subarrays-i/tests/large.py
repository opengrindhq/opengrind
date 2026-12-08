"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 500


def random_nums(rng):
    return {"nums": [rng.int(1, 100_000) for _ in range(N)], "k": rng.int(2, 60)}


def long_run(rng):
    # A stretch that steps up by one for about 400 values, then random values that break it.
    start = rng.int(1, 1_000)
    nums = [start + i for i in range(400)]
    nums += [rng.int(1, 100_000) for _ in range(N - 400)]
    return {"nums": nums, "k": rng.int(50, 100)}


def top_value(rng):
    # Values near the top of the range, falling by two, so no block ever steps up by one.
    return {"nums": [100_000 - 2 * i for i in range(N)], "k": rng.int(2, 10)}
