"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_digits(rng):
    # 100,000 random digits, with no leading zero.
    digits = [chr(48 + rng.int(1, 9))]
    digits += [chr(48 + rng.int(0, 9)) for _ in range(N - 1)]
    return {"n": "".join(digits)}


def all_nines(rng):
    # Every digit is 9, so the largest digit is at its limit everywhere.
    return {"n": "9" * N}


def all_ones(rng):
    # Every digit is 1, so the number is itself deci-binary.
    return {"n": "1" * N}


def ones_then_nine(rng):
    # Ones everywhere except a 9 on the last digit, so the largest digit sits at the far end.
    return {"n": "1" * (N - 1) + "9"}
