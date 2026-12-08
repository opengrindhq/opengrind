"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 10000


def random_letters(rng):
    return {"s": "".join(chr(97 + rng.int(0, 25)) for _ in range(N))}


def alphabet_backwards(rng):
    # The alphabet in reverse, repeated to the limit: every letter returns once per block.
    block = "".join(chr(97 + 25 - i) for i in range(26))
    return {"s": block * 384 + "zyxwvutsrqponmlk"}


def one_letter(rng):
    return {"s": "k" * N}


def descending_runs(rng):
    # Each letter in a long run, from z down to a: the answer is the last arrangement a brute force would reach.
    return {"s": "z" * 400 + "".join(chr(97 + 24 - i) * 384 for i in range(25))}
