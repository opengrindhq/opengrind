"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def all_a(rng):
    return {"s": "a" * 4000}


def random_ab(rng):
    return {"s": "".join("ab"[rng.int(0, 1)] for _ in range(4000))}


def period_abcab(rng):
    return {"s": "abcab" * 800}
