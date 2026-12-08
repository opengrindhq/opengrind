"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_letters(rng):
    # A hundred random lowercase letters.
    return {"s": "".join(chr(97 + rng.int(0, 25)) for _ in range(100))}


def alphabet_repeat(rng):
    # The alphabet written over and over, cut to a hundred letters.
    return {"s": "".join(chr(97 + i % 26) for i in range(100))}


def single_letter(rng):
    # One letter repeated a hundred times.
    return {"s": "z" * 100}
