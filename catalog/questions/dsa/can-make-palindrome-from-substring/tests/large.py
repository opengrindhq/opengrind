"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

ALPHABET = "abcdefghijklmnopqrstuvwxyz"


def random_large(rng):
    s = "".join(ALPHABET[rng.int(0, 25)] for _ in range(100_000))
    queries = []
    for _ in range(100_000):
        left = rng.int(0, 99_999)
        right = rng.int(left, 99_999)
        queries.append([left, right, rng.int(0, 100_000)])
    return {"s": s, "queries": queries}


def two_letters_large(rng):
    s = "".join("ab"[rng.int(0, 1)] for _ in range(100_000))
    queries = []
    for _ in range(100_000):
        left = rng.int(0, 99_999)
        right = rng.int(left, 99_999)
        queries.append([left, right, rng.int(0, 3)])
    return {"s": s, "queries": queries}


def cycled_alphabet_large(rng):
    s = (ALPHABET * 3847)[:100_000]
    queries = []
    for _ in range(100_000):
        left = rng.int(0, 1_000)
        right = rng.int(99_000, 99_999)
        queries.append([left, right, rng.int(0, 100_000)])
    return {"s": s, "queries": queries}
