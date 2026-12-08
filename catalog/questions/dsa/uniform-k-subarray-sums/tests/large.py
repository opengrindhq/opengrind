"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 100_000


def large_random(rng):
    k = rng.int(2, 500)
    return {"arr": [rng.int(1, 1_000_000_000) for _ in range(N)], "k": k}


def large_k_one(rng):
    # K = 1 puts every element in one group, so the most common value is kept.
    return {"arr": [rng.int(1, 1000) for _ in range(N)], "k": 1}


def large_flat(rng):
    # Every element at the value limit: nothing needs replacing.
    return {"arr": [1_000_000_000] * N, "k": 50_000}
