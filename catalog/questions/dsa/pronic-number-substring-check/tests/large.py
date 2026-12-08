"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 100_000


def random_digits(rng):
    return {"s": "".join(str(rng.int(0, 9)) for _ in range(N))}


def all_sevens(rng):
    return {"s": "7" * N}


def odd_digits(rng):
    return {"s": "".join(str(2 * rng.int(0, 4) + 1) for _ in range(N))}
