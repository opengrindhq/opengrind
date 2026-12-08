"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def _letters(rng):
    return "".join(chr(97 + rng.int(0, 25)) for _ in range(N))


def random_letters(rng):
    return {"s": _letters(rng), "k": rng.int(0, 25)}


def random_tight(rng):
    return {"s": _letters(rng), "k": 2}


def zigzag_full(rng):
    # Far-apart letters back and forth, with k at its largest, so every pair of neighbours is allowed.
    return {"s": "az" * (N // 2), "k": 25}
