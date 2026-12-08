"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""


def random_ab(rng):
    return {"s": "".join("ab"[rng.int(0, 1)] for _ in range(1000))}


def random_alphabet(rng):
    return {"s": "".join(chr(97 + rng.int(0, 25)) for _ in range(1000))}


def uniform_row(rng):
    return {"s": "z" * 1000}
