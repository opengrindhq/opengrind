"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""

N = 200000


def random_dates(rng):
    return {"dates": [[rng.int(1, 31), rng.int(1, 12), rng.int(2000, 2099)] for _ in range(N)]}


def descending_years(rng):
    # Years fall steadily from 2099 towards 2000, so the input is far from sorted.
    return {"dates": [[1 + i % 31, 1 + i % 12, 2099 - i * 100 // N] for i in range(N)]}


def same_date(rng):
    # Every date is the latest allowed, 31 December 2099.
    return {"dates": [[31, 12, 2099] for _ in range(N)]}
