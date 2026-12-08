"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

LIMIT = 10 ** 9


def random_wide(rng):
    return {"nums": [rng.int(-LIMIT, LIMIT) for _ in range(1000)]}


def alternating_extremes(rng):
    # Values swing between the two limits, with a random sign pattern that is not a plain alternation.
    return {"nums": [LIMIT if (i % 2 == 0) != (rng.int(0, 9) == 0) else -LIMIT for i in range(1000)]}


def ramp(rng):
    # Rises in even steps from the lowest limit to the highest, so every piece's extremes are its ends.
    return {"nums": [-LIMIT + i * (2 * LIMIT // 999) for i in range(1000)]}
