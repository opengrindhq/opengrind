"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000
SMALL = "abcdefghijklmnopqrstuvwxyz"
LETTERS = SMALL + SMALL.upper()


def random_word(rng):
    return {"word": "".join(LETTERS[rng.int(0, 51)] for _ in range(2 * N))}


def small_then_capital(rng):
    smalls = "".join(SMALL[rng.int(0, 25)] for _ in range(N))
    capitals = "".join(SMALL[rng.int(0, 25)].upper() for _ in range(N))
    return {"word": smalls + capitals}
