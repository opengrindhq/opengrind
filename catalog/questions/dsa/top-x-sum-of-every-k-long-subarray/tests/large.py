"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_values(rng):
    # Values across the whole range, with a window of about half the array, so many windows are long.
    return {"nums": [rng.int(1, 10**9) for _ in range(N)], "k": rng.int(40000, 60000), "x": rng.int(1, 500)}


def dense_values(rng):
    # Only fifty distinct values, so counts tie often and the tie-break decides many windows.
    return {"nums": [rng.int(1, 50) for _ in range(N)], "k": 50000, "x": 7}


def wide_values(rng):
    # Large values with short windows: the most distinct values inside each window.
    return {"nums": [rng.int(1, 10**9) for _ in range(N)], "k": 1000, "x": 500}
