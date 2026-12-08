"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 1000


def _letters(rng):
    return "".join(chr(97 + rng.int(0, 25)) for _ in range(N))


def random_k1(rng):
    return {"s": _letters(rng), "k": 1}


def random_k2(rng):
    return {"s": _letters(rng), "k": 2}


def low_k1(rng):
    return {"s": "z" * (N - 1) + "a", "k": 1}
