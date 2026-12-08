"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def one_then_zeros(rng):
    # The longest allowed input: a single 1 followed by 999 zeros.
    return {"num": "1" + "0" * 999}


def random_tail(rng):
    # A 1000-digit number with zeros inside it and exactly 51 trailing zeros.
    head = str(rng.int(1, 9))
    body = "".join(str(rng.int(0, 9)) for _ in range(947))
    last = str(rng.int(1, 9))
    return {"num": head + body + last + "0" * 51}


def random_no_tail(rng):
    # A 1000-digit number whose last digit is not zero, so nothing is removed.
    head = str(rng.int(1, 9))
    body = "".join(str(rng.int(0, 9)) for _ in range(998))
    last = str(rng.int(1, 9))
    return {"num": head + body + last}
