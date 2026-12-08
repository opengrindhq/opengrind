# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.

N = 50_000


def random_big(rng):
    return {"arr": [rng.int(0, 1_000_000_000) for _ in range(N)], "target": rng.int(0, 1_000_000_000)}


def small_values_big(rng):
    # Small values repeat a lot, so many stretches match.
    return {"arr": [rng.int(0, 7) for _ in range(N)], "target": 3}


def all_equal_big(rng):
    # Every element at the limit: the answer depends only on the length parity.
    return {"arr": [1_000_000_000] * N, "target": 0}
