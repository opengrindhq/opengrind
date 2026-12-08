"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

LOW = -10000
HIGH = 10000


def full_span(rng):
    # Every second value across the whole range: 10,000 strictly increasing numbers.
    return {"nums": list(range(LOW, HIGH, 2))}


def random_sorted(rng):
    # 10,000 distinct values picked at random from the range, then sorted.
    return {"nums": sorted(rng.sample(list(range(LOW, HIGH + 1)), 10000))}


def random_small(rng):
    return {"nums": sorted(rng.sample(list(range(LOW, HIGH + 1)), rng.int(1, 300)))}
