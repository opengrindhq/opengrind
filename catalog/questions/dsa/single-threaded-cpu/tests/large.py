"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_tasks(rng):
    # Releases and durations spread across the whole range.
    return {"tasks": [[rng.int(1, 10**9), rng.int(1, 10**9)] for _ in range(N)]}


def dense_random(rng):
    # Small values, so many tasks share a release and a duration.
    return {"tasks": [[rng.int(1, 1000), rng.int(1, 1000)] for _ in range(N)]}


def same_release(rng):
    # Every task is released at the last moment allowed, and the clock runs up past 32 bits.
    return {"tasks": [[10**9, rng.int(1, 10**9)] for _ in range(N)]}
