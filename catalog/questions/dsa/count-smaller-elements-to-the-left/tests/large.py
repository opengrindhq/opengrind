"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 10_000


def large_random(rng):
    arr = rng.sample(list(range(0, 100_001)), N)
    return {"arr": arr, "k": rng.int(0, N - 1)}


def large_increasing(rng):
    return {"arr": [i * 10 for i in range(N)], "k": N - 1}


def large_value_limit(rng):
    arr = rng.sample(list(range(0, 100_000)), N - 1)
    k = rng.int(0, N - 1)
    arr.insert(k, 100_000)
    return {"arr": arr, "k": k}
