"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

LENGTH = 500_000
SYMBOLS = [chr(c) for c in range(48, 58)] + [chr(c) for c in range(65, 91)] + [chr(c) for c in range(97, 123)]


def random_large(rng):
    # 500,000 characters from all 62 symbols: about 62 blocks of similar size.
    return {"s": "".join(SYMBOLS[rng.int(0, 61)] for _ in range(LENGTH))}


def skewed_large(rng):
    # Four in five characters are a, so the first block is huge and the rest are scattered.
    return {"s": "".join("a" if rng.int(1, 5) <= 4 else SYMBOLS[rng.int(0, 61)] for _ in range(LENGTH))}


def two_symbols_large(rng):
    # Two blocks of the same size: any order of the two blocks is right.
    return {"s": "x" * 250_000 + "y" * 250_000}
