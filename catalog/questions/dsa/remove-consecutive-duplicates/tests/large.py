"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 1000
LETTERS = "abcdefghijklmnopqrstuvwxyz"


def random_small(rng):
    return {"s": "".join(LETTERS[rng.int(0, 2)] for _ in range(40))}


def random_full(rng):
    return {"s": "".join(LETTERS[rng.int(0, 25)] for _ in range(N))}


def runs_full(rng):
    # Runs of equal letters, each one to twelve long, filling the whole string.
    parts, total = [], 0
    while total < N:
        length = min(rng.int(1, 12), N - total)
        parts.append(LETTERS[rng.int(0, 25)] * length)
        total += length
    return {"s": "".join(parts)}
