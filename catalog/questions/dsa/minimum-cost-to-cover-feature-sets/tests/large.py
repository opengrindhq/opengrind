"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 500


def random_models(rng):
    cost = [rng.int(1, 10000) for _ in range(N)]
    features = [rng.int(0, 3) for _ in range(N)]
    return {"cost": cost, "features": features}


def full_models(rng):
    # Every model at the cost limit and with both features: the largest possible answers.
    return {"cost": [10000] * N, "features": [3] * N}


def sparse_models(rng):
    # Most models have no features; a few have feature A or feature B alone.
    features = [0 if rng.int(0, 20) > 0 else rng.int(1, 2) for _ in range(N)]
    cost = [rng.int(1, 10000) for _ in range(N)]
    return {"cost": cost, "features": features}
