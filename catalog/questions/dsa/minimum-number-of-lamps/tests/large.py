"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 50_000


def random_long(rng):
    return {"s": "".join("*" if rng.int(0, 9) == 0 else "." for _ in range(N))}


def all_dots_long(rng):
    return {"s": "." * N}


def spaced_long(rng):
    return {"s": "".join("*" if i % 7 == 0 else "." for i in range(N))}
