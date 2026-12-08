"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""


def random_letters(rng):
    return {"s": "".join(chr(97 + rng.int(0, 25)) for _ in range(15))}


def two_letters(rng):
    return {"s": "".join(chr(97 + rng.int(0, 1)) for _ in range(15))}


def eight_and_seven(rng):
    letters = ["a"] * 8 + ["b"] * 7
    rng.shuffle(letters)
    return {"s": "".join(letters)}
