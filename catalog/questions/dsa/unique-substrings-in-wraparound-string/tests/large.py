"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_letters(rng):
    return {"s": "".join(chr(97 + rng.int(0, 25)) for _ in range(N))}


def alphabet_repeated(rng):
    # The whole alphabet over and over: one run that never breaks, the longest possible.
    return {"s": "".join(chr(97 + i % 26) for i in range(N))}


def runs_of_letters(rng):
    # Short runs of consecutive letters, each starting at a random letter, joined together.
    pieces = []
    total = 0
    while total < N:
        start = rng.int(0, 25)
        length = rng.int(1, 30)
        pieces.append("".join(chr(97 + (start + k) % 26) for k in range(length)))
        total += length
    return {"s": "".join(pieces)[:N]}
