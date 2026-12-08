"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

SQUARES = [[r, c] for r in range(1, 9) for c in range(1, 9)]


def random_four(rng):
    pieces = ["rook", "rook", "bishop", "bishop"]
    rng.shuffle(pieces)
    positions = [list(p) for p in rng.sample(SQUARES, 4)]
    return {"pieces": pieces, "positions": positions}


def queen_mix(rng):
    pieces = ["queen", "rook", "bishop", "rook"]
    rng.shuffle(pieces)
    positions = [list(p) for p in rng.sample(SQUARES, 4)]
    return {"pieces": pieces, "positions": positions}
