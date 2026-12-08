"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 500


def max_size_random(rng):
    return {
        "arr1": [rng.int(-1000, 1000) for _ in range(N)],
        "arr2": [rng.int(-1000, 1000) for _ in range(N)],
        "d": rng.int(0, 5),
    }


def max_size_limits(rng):
    # Both arrays at the ends of the value range, with d small enough that nothing is close.
    return {"arr1": [1000] * N, "arr2": [-1000] * N, "d": 100}


def max_size_wide_gaps(rng):
    # arr1 holds only negative values and arr2 only positive ones; every gap is over 1000.
    return {
        "arr1": [-1000 + i for i in range(N)],
        "arr2": [1000 - i for i in range(N)],
        "d": 100,
    }
