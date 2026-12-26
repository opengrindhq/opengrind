"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
The expected answers are computed by the build, never written here."""

N = 100_000


def random_values(rng):
    return {"nums": [rng.int(-10_000, 10_000) for _ in range(N)]}


def rising_values(rng):
    # Values climb from the bottom of the range to the top, so almost nothing is a leader.
    return {"nums": [-10_000 + i * 20_000 // N for i in range(N)]}


def falling_values(rng):
    # Values fall from the top of the range in runs of equal values, so the last of each run is a leader.
    return {"nums": [10_000 - i * 20_000 // N for i in range(N)]}
