"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 10_000


def sorted_random(rng):
    return {"nums": sorted(rng.int(-10_000, 10_000) for _ in range(N))}


def all_negative(rng):
    return {"nums": sorted(-rng.int(1, 10_000) for _ in range(N))}


def mostly_zero(rng):
    # Four in five entries are zero, so the answer has many repeated zeros.
    return {"nums": sorted(0 if rng.int(1, 10) <= 8 else rng.int(-10_000, 10_000) for _ in range(N))}
