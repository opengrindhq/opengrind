"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 1000


def random_row(rng):
    return {"arr": [rng.int(-10**6, 10**6) for _ in range(N)]}


def zigzag_max(rng):
    # Climbs by 2 for 500 steps, then falls: the whole array is bitonic, so the answer is N.
    return {"arr": [2 * i for i in range(500)] + [2 * (499 - i) + 1 for i in range(500)]}


def repeats_large(rng):
    # Only ten distinct values, so most neighbours are equal and can't both be used in a run.
    return {"arr": [rng.int(0, 9) for _ in range(N)]}
