"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_letters(rng):
    return {"s": "".join(chr(ord("a") + rng.int(0, 25)) for _ in range(N))}


def two_blocks(rng):
    # The first half is all a, the second half all z: every z pairs with an a, and the gaps grow.
    return {"s": "a" * (N // 2) + "z" * (N // 2)}


def two_letters(rng):
    return {"s": "".join("a" if rng.int(0, 1) == 0 else "z" for _ in range(N))}
