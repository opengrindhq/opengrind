"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

LETTERS = "abcdefghijklmnopqrstuvwxyz"
CHARS = LETTERS + " "


def random_text(rng):
    return {"s": "".join(CHARS[rng.int(0, 26)] for _ in range(100_000))}


def all_z(rng):
    # Every letter sits on the same key, so every pair needs a #.
    return {"s": "z" * 100_000}


def mostly_spaces(rng):
    out = []
    for _ in range(100_000):
        if rng.int(0, 9) == 0:
            out.append(LETTERS[rng.int(0, 25)])
        else:
            out.append(" ")
    return {"s": "".join(out)}
