"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_bits(rng):
    # Fifty characters, each a random zero or one.
    return {"s": "".join("1" if rng.int(0, 1) == 1 else "0" for _ in range(50))}


def split_bits(rng):
    # Twenty-five zeroes then twenty-five ones: the whole string is one balanced piece.
    return {"s": "0" * 25 + "1" * 25}


def alternating_bits(rng):
    # Zero and one in turn: every neighbouring pair is a balanced piece.
    return {"s": "01" * 25}
