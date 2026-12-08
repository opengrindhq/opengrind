"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 10000


def random_jobs(rng):
    return {"jobs": [[i + 1, rng.int(1, N), rng.int(1, 500)] for i in range(N)]}


def random_tight(rng):
    # Deadlines bunched near the start, so many jobs compete for the same few slots.
    return {"jobs": [[i + 1, rng.int(1, 100), rng.int(1, 500)] for i in range(N)]}


def all_fit(rng):
    # Every deadline is the last slot, so every job can run.
    return {"jobs": [[i + 1, N, rng.int(1, 500)] for i in range(N)]}
