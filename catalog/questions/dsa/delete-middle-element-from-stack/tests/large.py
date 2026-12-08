# Generators for the large tests. Each takes the harness rng and returns the arguments by name.

N = 100_000


def random_row(rng):
    return {"stack": [rng.int(-10 ** 9, 10 ** 9) for _ in range(N)]}


def rising_row(rng):
    return {"stack": [i * 20_000 - 10 ** 9 for i in range(N)]}


def full_row(rng):
    return {"stack": [10 ** 9] * N}
