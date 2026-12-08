"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_max(rng):
    weights = [rng.int(1, 10**9) for _ in range(N)]
    return {"weights": weights, "k": rng.int(1, N)}


def zigzag_max(rng):
    # Every third marble is heavy and the rest are light, so each cut costs either 2 or 10^9 + 1.
    weights = [10**9 if i % 3 == 0 else 1 for i in range(N)]
    return {"weights": weights, "k": N // 3}


def rising_max(rng):
    # Weights climb in steps of 10,000, so no two cut costs are equal.
    weights = [i * 10_000 + 1 for i in range(N)]
    return {"weights": weights, "k": N // 2}
