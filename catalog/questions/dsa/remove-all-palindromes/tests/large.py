"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""


def random_word(rng):
    return {"s": "".join(chr(97 + rng.int(0, 25)) for _ in range(1000))}


def cycle_word(rng):
    return {"s": "abcde" * 200}


def long_run(rng):
    return {"s": "z" * 1000}


def two_letters(rng):
    return {"s": "".join("xy"[rng.int(0, 1)] for _ in range(1000))}
