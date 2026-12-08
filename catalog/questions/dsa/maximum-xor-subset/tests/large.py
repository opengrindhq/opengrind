# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
# Expected outputs are computed by the build, never written here.

N = 100_000


def random_row(rng):
    # Values spread across the whole range, so the top bits are all in play.
    return {"arr": [rng.int(1, 1_000_000_000) for _ in range(N)]}


def value_limit_row(rng):
    # Starts at the largest allowed value, then random values fill the rest.
    return {"arr": [1_000_000_000] + [rng.int(1, 1_000_000_000) for _ in range(N - 1)]}


def narrow_row(rng):
    # Small values with many repeats.
    return {"arr": [rng.int(1, 255) for _ in range(N)]}
