"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

LIMIT = 200_000


def random_runs(rng):
    pieces = []
    total = 0
    while total < LIMIT:
        letter = chr(97 + rng.int(0, 25))
        run = min(rng.int(1, 12), LIMIT - total)
        pieces.append(letter * run)
        total += run
    return {"word": "".join(pieces)}


def one_letter(rng):
    return {"word": "a" * LIMIT}


def alternating(rng):
    return {"word": "ab" * (LIMIT // 2)}
