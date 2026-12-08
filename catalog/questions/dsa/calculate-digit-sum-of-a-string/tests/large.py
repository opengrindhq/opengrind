"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100


def ones_at_limit(rng):
    # The longest allowed string, every digit 1, with the smallest group size: many rounds of equal sums.
    return {"s": "1" * N, "k": 2}


def nines_at_limit(rng):
    # Every digit 9, so each chunk sum is two digits at the start and the carries keep the string long.
    return {"s": "9" * N, "k": 2}


def random_digits(rng):
    # A random string of the longest allowed length, with a random group size.
    digits = "".join(str(rng.int(0, 9)) for _ in range(N))
    return {"s": digits, "k": rng.int(3, 99)}
