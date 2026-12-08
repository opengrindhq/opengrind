"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_values(rng):
    # The limit length with random values: the first stretch is usually short.
    return {"nums": [rng.int(1, 50) for _ in range(50)]}


def long_climb(rng):
    # A long stretch at the start, then random values, so the sum is large and the count-up is long.
    start = rng.int(1, 5)
    climb = list(range(start, start + 30))
    tail = [rng.int(1, 50) for _ in range(20)]
    return {"nums": climb + tail}


def all_fifties(rng):
    # Fifty copies of the largest value: the run is one number long, and 50 is already present.
    return {"nums": [50] * 50}


def full_climb(rng):
    # Every value from 1 to 50 in order: the whole list is one stretch.
    return {"nums": list(range(1, 51))}
