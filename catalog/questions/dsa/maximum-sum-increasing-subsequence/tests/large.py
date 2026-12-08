"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 1000


def random_row(rng):
    return {"weights": [rng.int(1, 100000) for _ in range(N)]}


def rising_row(rng):
    # Sorted random weights: most of the row can be chained, so the answer is large.
    return {"weights": sorted([rng.int(1, 100000) for _ in range(N)])}


def full_row(rng):
    # Every weight at the limit: no two can chain, so the answer is one dumbbell.
    return {"weights": [100000] * N}
