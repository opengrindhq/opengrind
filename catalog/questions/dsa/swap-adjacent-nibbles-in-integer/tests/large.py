"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""


def random_full(rng):
    return {"n": rng.int(0, 4294967295)}


def high_range(rng):
    return {"n": rng.int(2147483648, 4294967295)}


def nibble_pattern(rng):
    n = 0
    for _ in range(8):
        n = n * 16 + rng.int(0, 15)
    return {"n": n}
