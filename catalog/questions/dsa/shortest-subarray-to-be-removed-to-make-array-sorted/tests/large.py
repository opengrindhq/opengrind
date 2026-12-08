"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_row(rng):
    return {"arr": [rng.int(0, 1_000_000_000) for _ in range(N)]}


def dip_row(rng):
    # Rises by steps of 10,000, then one value near the middle drops far below its neighbours.
    arr = [i * 10_000 for i in range(N)]
    arr[rng.int(40_000, 60_000)] = rng.int(0, 9_999)
    return {"arr": arr}


def falling_row(rng):
    # Falls by steps of 10,000 from a billion down to 10,000.
    return {"arr": [1_000_000_000 - i * 10_000 for i in range(N)]}
