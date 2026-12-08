"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_sorted(rng):
    return {"citations": sorted(rng.int(0, 1000) for _ in range(N))}


def ramp(rng):
    # Counts climb evenly from 0 to 1000, so the first passing position is near the end of the list.
    return {"citations": [i * 1001 // N for i in range(N)]}


def all_at_limit(rng):
    # Every paper at the limit: the h-index is capped at 1000, not at the paper count.
    return {"citations": [1000] * N}
