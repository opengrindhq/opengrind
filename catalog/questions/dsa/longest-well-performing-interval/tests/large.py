"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 10_000


def random_hours(rng):
    return {"hours": [rng.int(0, 16) for _ in range(N)]}


def all_max(rng):
    # Every day at the limit: every day is tiring, so the whole list is well-performing.
    return {"hours": [16] * N}


def walk(rng):
    # Each day is either 16 hours (tiring) or 0 hours (restful), chosen at random.
    return {"hours": [16 if rng.int(0, 1) else 0 for _ in range(N)]}
