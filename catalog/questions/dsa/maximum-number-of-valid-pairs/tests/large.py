# Generators for the large tests. Each takes the harness rng and returns the arguments by name.

N = 100_000


def random_pairs(rng):
    arr1 = [rng.int(0, 1_000_000_000) for _ in range(N)]
    arr2 = [rng.int(0, 1_000_000_000) for _ in range(N)]
    return {'arr1': arr1, 'arr2': arr2, 'd': rng.int(0, 1_000_000)}


def wide_range(rng):
    # Values across the full allowed range, with a large d.
    arr1 = [rng.int(-1_000_000_000, 1_000_000_000) for _ in range(N)]
    arr2 = [rng.int(-1_000_000_000, 1_000_000_000) for _ in range(N)]
    return {'arr1': arr1, 'arr2': arr2, 'd': rng.int(0, 1_000_000_000)}


def tight_range(rng):
    # Values in a small band, so many values repeat and windows hold several candidates.
    arr1 = [rng.int(0, 500) for _ in range(N)]
    arr2 = [rng.int(0, 500) for _ in range(N)]
    return {'arr1': arr1, 'arr2': arr2, 'd': rng.int(0, 3)}
