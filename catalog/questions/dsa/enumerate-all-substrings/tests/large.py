"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 200


def random_letters(rng):
    return {"s": "".join(chr(97 + rng.int(0, 25)) for _ in range(N))}


def all_same(rng):
    return {"s": "a" * N}


def cycling_alphabet(rng):
    return {"s": ("abcdefghijklmnopqrstuvwxyz" * 8)[:N]}
