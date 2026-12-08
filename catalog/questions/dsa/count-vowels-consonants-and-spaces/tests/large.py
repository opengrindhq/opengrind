"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000
MIXED = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ      "


def random_small(rng):
    alphabet = "aAeEzZyY  "
    return {"s": "".join(alphabet[rng.int(0, len(alphabet) - 1)] for _ in range(50))}


def random_large(rng):
    return {"s": "".join(MIXED[rng.int(0, len(MIXED) - 1)] for _ in range(N))}


def vowel_block(rng):
    return {"s": "AEIOUaeiou" * (N // 10)}
