"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 10_000


def random_digits(rng):
    # A first digit from 1 to 9 keeps the array free of leading zeros.
    digits = [rng.int(1, 9)] + [rng.int(0, 9) for _ in range(N - 1)]
    return {"num": digits, "k": rng.int(1, 10_000)}


def all_nines(rng):
    return {"num": [9] * N, "k": 10_000}


def long_carry(rng):
    # A one, then nines: adding 1 ripples a carry through every digit.
    return {"num": [1] + [9] * (N - 1), "k": 1}
