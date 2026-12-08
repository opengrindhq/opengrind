# Generators for the large tests. Each takes the seeded rng and returns the arguments by name.

N = 10_000


def powers_row(rng):
    return {"nums": [2 ** rng.int(0, 29) for _ in range(N)], "ratio": 2}


def equal_row(rng):
    return {"nums": [1] * N, "ratio": 1}


def small_pool_row(rng):
    return {"nums": [rng.int(1, 100) for _ in range(N)], "ratio": 1}
