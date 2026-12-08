"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 10_000


def random_letters(rng):
    return {"s": "".join(chr(97 + rng.int(0, 25)) for _ in range(N)), "k": 3}


def two_letters(rng):
    return {"s": "".join("ab"[rng.int(0, 1)] for _ in range(N)), "k": 1}


def blocks(rng):
    # Runs of one letter, up to 40 long, so most cuts fall on run boundaries and a few land inside a run.
    pieces, total = [], 0
    while total < N:
        run = rng.int(1, 40)
        pieces.append(chr(97 + rng.int(0, 5)) * run)
        total += run
    return {"s": "".join(pieces)[:N], "k": 2}
