"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

LENGTH = 50


def random_digits(rng):
    return {"s": "".join(str(rng.int(0, 9)) for _ in range(LENGTH))}


def paired_digits(rng):
    # Every digit doubled, with neighbouring pairs always different, so repeats sit every other place.
    digits, prev = [], 0
    for _ in range(LENGTH // 2):
        prev = (prev + rng.int(1, 9)) % 10
        digits.append(prev)
    return {"s": "".join(str(d) * 2 for d in digits)}


def one_digit(rng):
    # One digit repeated to the limit: the longest answer is two, however long the string is.
    return {"s": str(rng.int(0, 9)) * LENGTH}
