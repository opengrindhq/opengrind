"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100


def random_digits(rng):
    digits = [str(rng.int(1, 9)) for _ in range(N)]
    return {"number": "".join(digits), "digit": digits[rng.int(0, N - 1)]}


def nines_and_ones(rng):
    # Only the two digits at the ends of the range, and the 9 is the digit to remove.
    digits = ["9" if rng.int(0, 1) else "1" for _ in range(N)]
    digits[0] = "9"
    return {"number": "".join(digits), "digit": "9"}


def all_nines(rng):
    return {"number": "9" * N, "digit": "9"}
