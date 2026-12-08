"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 10_000


def random_big(rng):
    return {"arr": [rng.int(1, 100_000) for _ in range(N)], "target": rng.int(1, 100_000)}


def all_max(rng):
    # Every number at the limit: the total is 10,000 times the cap, so the cap lands on 10.
    return {"arr": [100_000] * N, "target": 100_000}


def ramp_up(rng):
    # Values climb from 10 to 100,000 in even steps, so the right cap sits in the middle of the list.
    return {"arr": [10 + i * 10 for i in range(N)], "target": rng.int(1, 100_000)}
