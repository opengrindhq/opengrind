"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 100_000


def random_mix(rng):
    pool = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789 ,.!?-"
    return {"s": "".join(pool[rng.int(0, len(pool) - 1)] for _ in range(N))}


def reversed_letters(rng):
    letters = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ"
    return {"s": "".join(letters[51 - i % 52] for i in range(N))}


def all_z(rng):
    return {"s": "Z" * N}
