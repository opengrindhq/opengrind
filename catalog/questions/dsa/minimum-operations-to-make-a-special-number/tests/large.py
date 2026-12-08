"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def all_ones(rng):
    return {"num": "1" * 100}


def random_digits(rng):
    digits = [str(rng.int(1, 9))] + [str(rng.int(0, 9)) for _ in range(99)]
    return {"num": "".join(digits)}


def one_then_zeros(rng):
    # A long run of zeros: the pair 00 at the end is cheap, and a lone zero is the fallback.
    return {"num": "1" + "0" * 98 + "5"}
