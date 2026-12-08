"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 30_000


def sorted_random(rng):
    # Random values in the allowed range, sorted, so repeats sit side by side.
    return {"nums": sorted(rng.int(-100, 100) for _ in range(N))}


def one_value(rng):
    # Every position holds the same value.
    return {"nums": [42] * N}


def full_span(rng):
    # Every value from minus one hundred to one hundred appears at least once, padded with random repeats.
    values = list(range(-100, 101)) + [rng.int(-100, 100) for _ in range(N - 201)]
    return {"nums": sorted(values)}
