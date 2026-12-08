# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.

N = 100_000


def random_big(rng):
    return {"nums": [rng.int(0, 1_000_000_000) for _ in range(N)], "k": rng.int(1, N)}


def all_max(rng):
    # Every value at the limit, so every pick has the same AND.
    return {"nums": [1_000_000_000] * N, "k": 50_000}


def pairs_big(rng):
    return {"nums": [rng.int(0, 1_000_000_000) for _ in range(N)], "k": 2}
