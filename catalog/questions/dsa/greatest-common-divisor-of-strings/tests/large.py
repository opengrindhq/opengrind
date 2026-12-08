"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def _letters(rng, k):
    return "".join(chr(65 + rng.int(0, 25)) for _ in range(k))


def random_repeat(rng):
    # One random piece repeated a few times in each string: the answer is at least the piece.
    k = rng.int(1, 20)
    piece = _letters(rng, k)
    a = rng.int(1, 1000 // k)
    b = rng.int(1, 1000 // k)
    return {"str1": piece * a, "str2": piece * b}


def random_unrelated(rng):
    # Two unrelated strings at the length limit: usually no answer at all.
    return {"str1": _letters(rng, 1000), "str2": _letters(rng, 999)}


def long_repeat(rng):
    # Both strings are long repetitions of the same two letters.
    return {"str1": "XY" * 500, "str2": "XY" * 250}
