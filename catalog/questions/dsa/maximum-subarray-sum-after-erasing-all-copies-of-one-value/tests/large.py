"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_large(rng):
    return {"nums": [rng.int(-10**6, 10**6) for _ in range(N)]}


def distinct_large(rng):
    # Every value different, so every deletion removes a single element.
    return {"nums": rng.sample(range(-10**6, 10**6 + 1), N)}


def negative_heavy(rng):
    # Mostly negative values with a few large positive spikes.
    return {"nums": [rng.int(-10**6, -1) if rng.int(0, 9) else rng.int(1, 10**6) for _ in range(N)]}
