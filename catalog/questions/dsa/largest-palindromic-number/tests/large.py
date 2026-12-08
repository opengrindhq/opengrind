"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_digits(rng):
    return {"num": "".join(str(rng.int(0, 9)) for _ in range(N))}


def all_nines(rng):
    return {"num": "9" * N}


def mostly_zeros(rng):
    return {"num": "0" * (N - 1) + "7"}
