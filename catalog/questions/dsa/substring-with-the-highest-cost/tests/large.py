"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000
ALPHABET = "abcdefghijklmnopqrstuvwxyz"


def mixed_letters(rng):
    # A random custom table of 1 to 26 letters with random costs, over a random string of the full length.
    count = rng.int(1, 26)
    chars = "".join(rng.sample(ALPHABET, count))
    vals = [rng.int(-1000, 1000) for _ in range(count)]
    s = "".join(ALPHABET[rng.int(0, 25)] for _ in range(N))
    return {"s": s, "chars": chars, "vals": vals}


def all_negative(rng):
    # Every letter costs -1000, so the best piece is the empty one: 0.
    return {"s": "z" * N, "chars": "z", "vals": [-1000]}


def all_high(rng):
    # Every letter costs 1000 in the table, so the whole string is the best piece: 100,000 × 1000.
    s = "".join(ALPHABET[rng.int(0, 25)] for _ in range(N))
    return {"s": s, "chars": ALPHABET, "vals": [1000] * 26}
