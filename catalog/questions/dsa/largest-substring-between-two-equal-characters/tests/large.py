"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

LETTERS = "abcdefghijklmnopqrstuvwxyz"


def random_letters(rng):
    # Three hundred letters from the whole alphabet.
    return {"s": "".join(LETTERS[rng.int(0, 25)] for _ in range(300))}


def random_two(rng):
    # Three hundred letters, each a or b: most letters repeat, many times.
    return {"s": "".join("ab"[rng.int(0, 1)] for _ in range(300))}


def alt_xy_max(rng):
    # The pattern x y repeated to the full length.
    return {"s": "xy" * 150}


def max_same(rng):
    # Three hundred copies of one letter.
    return {"s": "a" * 300}
