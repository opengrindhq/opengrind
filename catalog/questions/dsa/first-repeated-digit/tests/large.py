"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_digits(rng):
    return {"digits": "".join(str(rng.int(0, 9)) for _ in range(N))}


def unique_then_repeat(rng):
    # The first ten digits are all different, so the first repeat is the eleventh digit.
    return {"digits": "0123456789" + "5" * (N - 10)}


def same_digit(rng):
    return {"digits": "7" * N}
