"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""

N = 50_000


def big_random(rng):
    values = sorted(rng.int(-1_000_000, 1_000_000) for _ in range(N))
    start = rng.int(0, N - 1)
    return {"circle": values[start:] + values[:start], "insert_val": rng.int(-1_000_000, 1_000_000)}


def big_duplicates(rng):
    # Few distinct values, so many places fit and many values repeat.
    values = sorted(rng.int(0, 20) for _ in range(N))
    start = rng.int(0, N - 1)
    return {"circle": values[start:] + values[:start], "insert_val": rng.int(0, 20)}


def big_limits(rng):
    # Values run from the lowest limit to the highest, and the new value is the highest limit.
    values = [i * 40 - 1_000_000 for i in range(N)]
    start = N // 2
    return {"circle": values[start:] + values[:start], "insert_val": 1_000_000}
