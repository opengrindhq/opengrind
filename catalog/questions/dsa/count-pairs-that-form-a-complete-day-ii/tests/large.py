"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 500000


def all_same(rng):
    # Every hour is 999,999,984, which is a whole number of days, so every pair counts.
    return {"hours": [999999984] * N}


def residue_mix(rng):
    # Whole days plus 1 to 23 hours, so matching leftovers are common and the answer is large but not trivial.
    return {"hours": [24 * rng.int(0, 41666665) + rng.int(1, 23) for _ in range(N)]}


def full_range(rng):
    # Any hour from 1 to 10^9 at random.
    return {"hours": [rng.int(1, 10**9) for _ in range(N)]}
