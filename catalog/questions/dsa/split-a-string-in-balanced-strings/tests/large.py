"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

HALF = 500


def random_half(rng):
    # Shuffled, so the pieces are uneven and no fixed cut pattern works.
    letters = ["L"] * HALF + ["R"] * HALF
    rng.shuffle(letters)
    return {"s": "".join(letters)}


def repeated_pairs(rng):
    # Every two letters form a piece, so the answer is at its largest for this length.
    return {"s": "LR" * HALF}


def nested_half(rng):
    # One long run of L then R: the whole string is a single piece, however long it is.
    return {"s": "L" * HALF + "R" * HALF}
