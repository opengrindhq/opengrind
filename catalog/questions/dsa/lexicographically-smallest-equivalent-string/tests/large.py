"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 1000


def _letters(rng, n):
    return "".join(chr(97 + rng.int(0, 25)) for _ in range(n))


def random_pairs(rng):
    return {"s1": _letters(rng, N), "s2": _letters(rng, N), "base_str": _letters(rng, N)}


def all_z(rng):
    return {"s1": _letters(rng, N), "s2": _letters(rng, N), "base_str": "z" * N}


def few_pairs(rng):
    return {"s1": _letters(rng, 6), "s2": _letters(rng, 6), "base_str": _letters(rng, N)}
