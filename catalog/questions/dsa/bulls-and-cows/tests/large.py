"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 1000


def random_digits(rng):
    secret = "".join(str(rng.int(0, 9)) for _ in range(N))
    guess = "".join(str(rng.int(0, 9)) for _ in range(N))
    return {"secret": secret, "guess": guess}


def rotated_digits(rng):
    # Every digit of the guess is in the secret, but almost none sit in the same place.
    digits = [str(rng.int(0, 9)) for _ in range(N)]
    return {"secret": "".join(digits), "guess": "".join(digits[1:] + digits[:1])}


def all_bulls(rng):
    return {"secret": "9" * N, "guess": "9" * (N - 1) + "8"}


def zero_match(rng):
    return {"secret": "0" * N, "guess": "1" * (N // 2) + "0" * (N // 2)}
