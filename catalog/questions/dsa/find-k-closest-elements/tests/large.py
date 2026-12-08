"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 10_000


def random_sorted(rng):
    arr = sorted([rng.int(-10_000, 10_000) for _ in range(N)])
    return {"arr": arr, "k": 2_500, "x": rng.int(-10_000, 10_000)}


def spread_edges(rng):
    # Distinct values across the whole range; the best block sits at one end of the list.
    arr = sorted(rng.sample(list(range(-10_000, 10_001)), N))
    return {"arr": arr, "k": 5_000, "x": 10_000}


def all_same(rng):
    return {"arr": [rng.int(-10_000, 10_000)] * N, "k": N, "x": rng.int(-10_000, 10_000)}
