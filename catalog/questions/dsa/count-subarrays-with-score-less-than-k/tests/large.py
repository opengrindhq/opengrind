"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_row(rng):
    return {"nums": [rng.int(1, 100_000) for _ in range(N)], "k": rng.int(1, 10**15)}


def full_row(rng):
    # Every value at the limit. The whole list scores exactly 10^15, which is not below k.
    return {"nums": [100_000] * N, "k": 10**15}


def ramp_row(rng):
    # Values climb from 1 to 100,000. The limit sits in the middle of the score range.
    return {"nums": [i + 1 for i in range(N)], "k": rng.int(10**11, 10**12)}
