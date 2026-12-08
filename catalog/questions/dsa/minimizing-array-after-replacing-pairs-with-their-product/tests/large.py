# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.

N = 100_000


def random_row(rng):
    # Values from 1 to 10,000 (no zero), so runs grow and close at irregular places.
    return {"nums": [rng.int(1, 10_000) for _ in range(N)], "k": rng.int(1, 1_000_000_000)}


def small_values_row(rng):
    # Small values repeat a lot, so runs grow long before they close.
    return {"nums": [rng.int(1, 3) for _ in range(N)], "k": rng.int(1, 1_000_000_000)}


def capped_row(rng):
    # Every element at the limit with the largest k: pairs fit, triples do not.
    return {"nums": [10_000] * N, "k": 1_000_000_000}
