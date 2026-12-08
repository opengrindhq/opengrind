"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 50_000


def random_large(rng):
    return {"nums": [rng.int(1, 100_000) for _ in range(N)], "k": rng.int(20, 60)}


def all_odd_large(rng):
    # Every value is odd, so the answer counts the pieces of exactly k values; k is half the array.
    return {"nums": [2 * rng.int(0, 49_999) + 1 for _ in range(N)], "k": 25_000}


def rare_odd_large(rng):
    # Almost every value is even, with an odd value about one time in a hundred.
    return {"nums": [2 * rng.int(1, 49_999) + (1 if rng.int(0, 99) == 0 else 0) for _ in range(N)], "k": 300}
