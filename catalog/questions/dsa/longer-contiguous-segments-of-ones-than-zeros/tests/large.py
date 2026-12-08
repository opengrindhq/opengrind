"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_bits(rng):
    # 100 random characters, each a 0 or a 1.
    return {"s": "".join("01"[rng.int(0, 1)] for _ in range(100))}


def ones_then_zero(rng):
    # 99 ones and a single zero at the end: the longest block of 1s is far longer.
    return {"s": "1" * 99 + "0"}


def alternating(rng):
    # 1010 and so on: every block has length 1, so neither longest block is longer.
    return {"s": "10" * 50}
