"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100
LETTERS = "abcdefghijklmnopqrstuvwxyz"


def _letters(rng):
    return "".join([LETTERS[rng.int(0, 25)] for _ in range(N)])


def random_shuffle(rng):
    indices = list(range(N))
    rng.shuffle(indices)
    return {"s": _letters(rng), "indices": indices}


def reversed_positions(rng):
    return {"s": _letters(rng), "indices": list(range(N - 1, -1, -1))}


def identity_positions(rng):
    return {"s": _letters(rng), "indices": list(range(N))}
