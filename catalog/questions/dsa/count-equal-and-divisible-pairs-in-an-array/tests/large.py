"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100


def random_values(rng):
    return {"nums": [rng.int(1, 100) for _ in range(N)], "k": rng.int(1, 100)}


def few_values(rng):
    # Only three different values, so most positions share a value and the equal pairs are many.
    return {"nums": [rng.int(1, 3) for _ in range(N)], "k": 6}


def big_k(rng):
    # The largest k, so almost every product that is not 0 fails the divisibility test.
    return {"nums": [rng.int(1, 100) for _ in range(N)], "k": 100}
