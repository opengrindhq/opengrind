"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 3000


def long_random(rng):
    return {"s": "".join(chr(97 + rng.int(0, 25)) for _ in range(N))}


def descending_blocks(rng):
    # Runs of 116 equal letters, from z down to a: never sorted, and most letters repeat.
    return {"s": "".join(chr(122 - i // 116) for i in range(N))}


def two_letters(rng):
    return {"s": "".join("ab"[rng.int(0, 1)] for _ in range(N))}
