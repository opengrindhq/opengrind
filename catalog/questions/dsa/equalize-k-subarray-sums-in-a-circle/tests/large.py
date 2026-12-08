"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_values(rng):
    return {"arr": [rng.int(1, 10**9) for _ in range(N)], "k": rng.int(1, N)}


def ones_and_big(rng):
    # One group of 100,000 values alternating between 1 and 10^9: the answer is far past 32 bits.
    return {"arr": [1 if i % 2 == 0 else 10**9 for i in range(N)], "k": 99_999}


def halves(rng):
    # k is half the length, so there are 50,000 groups of two positions each.
    return {"arr": [rng.int(1, 1000) for _ in range(N)], "k": 50_000}
