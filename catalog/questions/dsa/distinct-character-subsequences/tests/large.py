"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""


def all_t(rng):
    return {"s": "t" * 15}


def random_small(rng):
    letters = "abcd"
    return {"s": "".join([letters[rng.int(0, 3)] for _ in range(15)])}


def random_distinct(rng):
    letters = list("abcdefghijklmnopqrstuvwxyz")
    return {"s": "".join(rng.sample(letters, 15))}


def falling_alphabet(rng):
    # Fifteen different letters in descending order.
    return {"s": "zyxwvutsrqponml"}


def rising_alphabet(rng):
    # Fifteen different letters in ascending order.
    return {"s": "abcdefghijklmno"}
