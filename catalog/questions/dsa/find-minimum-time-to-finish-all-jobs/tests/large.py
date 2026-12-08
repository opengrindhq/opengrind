"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

JOBS = 12
MAX_TIME = 10_000_000


def random_jobs(rng):
    return {"jobs": [rng.int(1, MAX_TIME) for _ in range(JOBS)], "k": rng.int(2, 6)}


def large_values(rng):
    # Every job takes close to the limit, so the answer is a sum of big numbers.
    return {"jobs": [rng.int(9_000_000, MAX_TIME) for _ in range(JOBS)], "k": rng.int(5, 11)}


def small_values(rng):
    # Small times repeat a lot, so many splits tie.
    return {"jobs": [rng.int(1, 9) for _ in range(JOBS)], "k": rng.int(3, 7)}
