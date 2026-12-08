"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 2000


def random_five(rng):
    return {"s": "".join(chr(97 + rng.int(0, 4)) for _ in range(N))}


def random_wide(rng):
    return {"s": "".join(chr(97 + rng.int(0, 25)) for _ in range(N))}


def repeat_a(rng):
    return {"s": "a" * N}


def random_short(rng):
    length = rng.int(1, 12)
    return {"s": "".join(chr(97 + rng.int(0, 2)) for _ in range(length))}
