"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_digits(rng):
    return {"s": "".join(str(rng.int(0, 9)) for _ in range(N))}


def two_digit_mix(rng):
    # Only the digits 1 and 2, so most stretches have several repeats and the good parts are long.
    return {"s": "".join(str(rng.int(1, 2)) for _ in range(N))}


def all_zeros(rng):
    return {"s": "0" * N}
