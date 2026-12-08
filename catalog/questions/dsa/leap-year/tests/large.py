# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
# The expected answers are computed by the build, never written here.

N = 100


def random_years(rng):
    return {"years": [rng.int(1000, 9999) for _ in range(N)]}


def century_years(rng):
    # Only years ending in 00, so every answer depends on the century rule.
    return {"years": [rng.int(10, 99) * 100 for _ in range(N)]}


def all_same_years(rng):
    return {"years": [2000] * N}
