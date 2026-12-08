"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def shuffled_blocks(rng):
    # One base string of 1,000 letters, then 100 random rearrangements of it, joined in order.
    base = [chr(97 + rng.int(0, 25)) for _ in range(1_000)]
    pieces = []
    for _ in range(100):
        piece = list(base)
        rng.shuffle(piece)
        pieces.extend(piece)
    return {"s": "".join(pieces)}


def one_letter_run(rng):
    return {"s": "z" * N}


def half_and_half(rng):
    return {"s": "a" * 50_000 + "b" * 50_000}
