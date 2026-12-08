"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 10_000


def random_digits(rng):
    return {"digits": [rng.int(0, 9) for _ in range(N)]}


def all_nines(rng):
    return {"digits": [9] * N}


def one_seven_in_zeros(rng):
    return {"digits": [0] * (N - 1) + [7]}
