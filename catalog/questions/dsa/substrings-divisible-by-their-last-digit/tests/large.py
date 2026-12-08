"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def _digits(rng, count):
    return "".join(str(rng.int(0, 9)) for _ in range(count))


def medium_digits(rng):
    return {"s": _digits(rng, 60)}


def max_digits(rng):
    return {"s": _digits(rng, 100_000)}


def all_ones_digits(rng):
    return {"s": "1" * 100_000}
