# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.

N = 5000


def random_list(rng):
    return {"head": [rng.int(1, 10**9) for _ in range(N)]}


def rising_list(rng):
    return {"head": [2 * i + 1 for i in range(N)]}


def full_list(rng):
    return {"head": [10**9] * N}
