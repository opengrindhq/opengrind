# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
# Expected outputs are computed by the build, never written here.

N = 100


def big_random_k(rng):
    return {"n": N, "k": rng.int(2, 60), "m": rng.int(2, 1_000_000_007)}


def big_connected(rng):
    return {"n": N, "k": 1, "m": rng.int(2, 1_000_000_007)}


def big_many(rng):
    return {"n": N, "k": rng.int(61, N), "m": rng.int(2, 1_000_000_007)}
