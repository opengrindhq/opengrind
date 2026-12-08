"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 5000


def random_row(rng):
    return {"arr": [rng.int(0, 1_000_000) for _ in range(N)]}


def few_values(rng):
    # Only seven different values, so almost every element must go.
    return {"arr": [rng.int(1, 7) for _ in range(N)]}


def all_max(rng):
    # Every element is the largest allowed value.
    return {"arr": [1_000_000] * N}


def spread_distinct(rng):
    # All values differ, spread across the range and shuffled, so nothing has to go.
    vals = [i * 199 for i in range(N)]
    rng.shuffle(vals)
    return {"arr": vals}
