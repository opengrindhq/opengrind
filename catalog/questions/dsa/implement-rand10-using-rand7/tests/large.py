"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

CALLS = 100_000


def hundred_thousand(rng):
    seed = rng.int(1, 1_000_000)
    return {"calls": ["Solution"] + ["rand10"] * CALLS, "inputs": [[seed]] + [[] for _ in range(CALLS)]}
