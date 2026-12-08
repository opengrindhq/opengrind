"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def long_k_one(rng):
    # The full length with letters, digits and dashes mixed, and k = 1.
    chars = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789-"
    return {"s": "".join(chars[rng.int(0, len(chars) - 1)] for _ in range(100_000)), "k": 1}


def long_random_k(rng):
    # The full length with letters, digits and dashes mixed, and a random k.
    chars = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789-"
    return {"s": "".join(chars[rng.int(0, len(chars) - 1)] for _ in range(100_000)), "k": rng.int(2, 10_000)}


def long_letters_k_max(rng):
    # No dashes at all, so the blocks are exact: 100,000 characters in blocks of 10,000.
    chars = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789"
    return {"s": "".join(chars[rng.int(0, len(chars) - 1)] for _ in range(100_000)), "k": 10_000}
