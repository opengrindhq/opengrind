"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 2000


def random_large(rng):
    return {"arr": [rng.int(0, 100_000_000) for _ in range(N)]}


def near_sorted_large(rng):
    # Values climb by 50,000 each step, then some neighbouring pairs swap, so many cuts stay safe.
    arr = [i * 50_000 for i in range(N)]
    for i in range(0, N - 1, 2):
        if rng.int(0, 1) == 1:
            arr[i], arr[i + 1] = arr[i + 1], arr[i]
    return {"arr": arr}


def narrow_values_large(rng):
    # Only four distinct values, so equal values sit on both sides of most cuts.
    return {"arr": [rng.int(0, 3) for _ in range(N)]}
