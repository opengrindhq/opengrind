"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_letters(rng):
    alphabet = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ"
    return {"s": "".join(alphabet[rng.int(0, 51)] for _ in range(100))}


def best_inside(rng):
    # A lone Q and a lone y bracket a run of 98 nice characters: the answer sits in the middle.
    return {"s": "Q" + "aA" * 49 + "y"}


def all_paired(rng):
    # Fifty letters, each followed by its other case: the whole string is nice.
    alphabet = "abcdefghijklmnopqrstuvwxyz"
    chars = []
    for _ in range(50):
        c = alphabet[rng.int(0, 25)]
        chars.append(c + c.upper())
    return {"s": "".join(chars)}
