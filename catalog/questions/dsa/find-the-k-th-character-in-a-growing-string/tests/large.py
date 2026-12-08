"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

LIMIT_K = 10 ** 14


def random_operations(rng):
    # One hundred operations of either kind, and a position anywhere in the final word.
    operations = [rng.int(0, 1) for _ in range(100)]
    return {"k": rng.int(1, LIMIT_K), "operations": operations}


def limit_k_ones(rng):
    # Every operation is a shift, and the position is the largest allowed.
    return {"k": LIMIT_K, "operations": [1] * 100}


def alternating_large(rng):
    # Doubling and shifting take turns, and the position sits just below the limit.
    return {"k": LIMIT_K - 1 - rng.int(0, 999), "operations": [i % 2 for i in range(100)]}
