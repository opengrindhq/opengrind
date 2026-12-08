"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

LETTERS = "abcdefghijklmnopqrstuvwxyz"


def big_random(rng):
    s = "".join([LETTERS[rng.int(0, 25)] for _ in range(1000)])
    t = "".join([LETTERS[rng.int(0, 25)] for _ in range(1000)])
    return {"s": s, "t": t}


def big_same(rng):
    # Every position agrees except the last, where a vowel meets a consonant.
    return {"s": "a" * 1000, "t": "a" * 999 + "z"}


def big_one_mismatch(rng):
    # One allowed consonant mismatch in the middle of otherwise equal strings.
    return {"s": "b" * 1000, "t": "b" * 500 + "c" + "b" * 499}
