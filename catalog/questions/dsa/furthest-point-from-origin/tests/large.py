"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

ALPHABET = "LR_"


def mixed_moves(rng):
    return {"moves": "".join(ALPHABET[rng.int(0, 2)] for _ in range(50))}


def all_wild(rng):
    # Every step is a wildcard at the length limit, so the walker can go 50 points away.
    return {"moves": "_" * 50}
