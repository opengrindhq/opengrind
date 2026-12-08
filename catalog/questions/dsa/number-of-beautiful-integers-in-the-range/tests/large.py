"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_wide(rng):
    # A range that starts low and ends near the top of the limit, with a random k.
    return {"low": rng.int(1, 10**8), "high": rng.int(9 * 10**8, 10**9), "k": rng.int(1, 20)}


def top_of_range(rng):
    # The range always ends at the largest allowed value.
    return {"low": rng.int(1, 10**6), "high": 10**9, "k": rng.int(2, 20)}


def full_k(rng):
    # The largest k, over a range that covers most nine-digit numbers.
    return {"low": rng.int(10**8, 2 * 10**8), "high": rng.int(8 * 10**8, 10**9), "k": 20}
