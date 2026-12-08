"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_large(rng):
    # A random number of the full length, with no leading zero, and k somewhere in the first half of the digits.
    digits = [str(rng.int(1, 9))] + [str(rng.int(0, 9)) for _ in range(N - 1)]
    return {"num": "".join(digits), "k": rng.int(1, 50_000)}


def non_decreasing(rng):
    # Digits in non-decreasing order: nothing ever drops, so every removal comes off the end.
    digits = sorted(str(rng.int(1, 9)) for _ in range(N))
    return {"num": "".join(digits), "k": 50_000}


def zero_run(rng):
    # One nonzero digit followed by a long run of zeros: the zeros must all be stripped at the end.
    return {"num": "1" + "0" * (N - 1), "k": 50_000}


def descending(rng):
    # Digits in non-increasing order, starting with a 9 so there is no leading zero.
    rest = sorted((str(rng.int(0, 9)) for _ in range(N - 1)), reverse=True)
    return {"num": "9" + "".join(rest), "k": 50_000}
