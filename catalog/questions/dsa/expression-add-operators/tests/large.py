"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

LENGTH = 10


def _digits(rng):
    return "".join(str(rng.int(0, 9)) for _ in range(LENGTH))


def random_digits(rng):
    return {"num": _digits(rng), "target": rng.int(-100, 100)}


def random_target(rng):
    return {"num": _digits(rng), "target": rng.int(-2147483648, 2147483647)}


def all_nines(rng):
    return {"num": "9" * LENGTH, "target": rng.int(-100, 100)}
