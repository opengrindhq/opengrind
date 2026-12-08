"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000
LOW = -1_000_000
HIGH = 1_000_000


def random_values(rng):
    # Distinct values picked at random across the whole range, in random order.
    seen = set()
    while len(seen) < N:
        seen.add(rng.int(LOW, HIGH))
    values = sorted(seen)
    rng.shuffle(values)
    return {"arr": values}


def spaced_values(rng):
    # Values exactly 20 apart, so every neighbouring pair ties for the smallest gap.
    values = [LOW + 20 * i for i in range(N)]
    rng.shuffle(values)
    return {"arr": values}


def one_closest(rng):
    # Values exactly 20 apart, except that the two lowest values sit only 19 apart.
    # The closest pair is then unique.
    values = [LOW + 20 * i for i in range(N)]
    values[0] = LOW + 1
    rng.shuffle(values)
    return {"arr": values}
