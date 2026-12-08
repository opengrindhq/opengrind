"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def near_limits(rng):
    # All three counts near the top of the range.
    return {"x": rng.int(40, 50), "y": rng.int(40, 50), "z": rng.int(40, 50)}


def tall_pieces(rng):
    # Many AB pieces, with AA and BB counts anywhere in range.
    return {"x": rng.int(1, 50), "y": rng.int(1, 50), "z": rng.int(45, 50)}


def balanced_counts(rng):
    # Equal AA and BB counts, so every piece can be used.
    count = rng.int(1, 50)
    return {"x": count, "y": count, "z": rng.int(1, 50)}
