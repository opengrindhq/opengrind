"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_values(rng):
    # Heights anywhere in the allowed range: mountains are common, so most inputs have an answer.
    return {"nums": [rng.int(1, 100_000_000) for _ in range(N)]}


def valley_shape(rng):
    # Falls to one low point in the middle, then climbs: no position has smaller values on both sides.
    return {"nums": [abs(i - N // 2) * 1000 + 1 for i in range(N)]}


def flat_max(rng):
    # Every value at the limit: no value is strictly higher than the values around it.
    return {"nums": [100_000_000] * N}
