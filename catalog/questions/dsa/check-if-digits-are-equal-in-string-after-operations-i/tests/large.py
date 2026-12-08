"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100


def random_digits(rng):
    return {"s": "".join(str(rng.int(0, 9)) for _ in range(N))}


def nines_and_zeros(rng):
    return {"s": "9" + "0" * (N - 2) + "9"}


def alternating(rng):
    return {"s": "19" * (N // 2)}
