"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000
TOP = 1_000_000


def random_pairs(rng):
    return {"cards": [rng.int(0, TOP) for _ in range(N)]}


def distinct_big(rng):
    # Every value is different, so no run can hold a matching pair.
    return {"cards": rng.sample(range(0, TOP + 1), N)}


def far_pair_big(rng):
    # The first card and the last card match, and every other card is different from all the rest.
    vals = rng.sample(range(0, TOP + 1), N - 1)
    return {"cards": vals + [vals[0]]}
