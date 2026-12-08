"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100


def random_letters(rng):
    return {"s": "".join(chr(65 + rng.int(0, 25)) for _ in range(N))}


def pieces(rng):
    # Twenty-five AB and twenty-five CD pieces in random order: every letter can go, in some order.
    parts = ["AB"] * 25 + ["CD"] * 25
    rng.shuffle(parts)
    return {"s": "".join(parts)}


def nested(rng):
    # Fifty A's, then fifty B's: each removal exposes the next pair, so everything goes.
    return {"s": "A" * 50 + "B" * 50}


def no_pairs(rng):
    # ACBD repeated: no AB or CD ever sits side by side, so nothing can be removed.
    return {"s": "ACBD" * 25}
