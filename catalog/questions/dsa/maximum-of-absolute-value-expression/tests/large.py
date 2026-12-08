"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 40000


def random_pairs(rng):
    return {
        "arr1": [rng.int(-10**6, 10**6) for _ in range(N)],
        "arr2": [rng.int(-10**6, 10**6) for _ in range(N)],
    }


def spread_out(rng):
    # The first array alternates between the two limits; the second is random.
    return {
        "arr1": [10**6 if i % 2 == 0 else -10**6 for i in range(N)],
        "arr2": [rng.int(-10**6, 10**6) for _ in range(N)],
    }


def rising(rng):
    # The first array rises steadily from one end of the range to the other.
    return {
        "arr1": [-10**6 + 50 * i for i in range(N)],
        "arr2": [10**6 - 50 * i for i in range(N)],
    }
