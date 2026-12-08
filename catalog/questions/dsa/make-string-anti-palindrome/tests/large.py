"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""

N = 100_000


def random_word(rng):
    return {"s": "".join(chr(97 + rng.int(0, 25)) for _ in range(N))}


def two_letters(rng):
    # Exactly half a's and half b's: the answer exists but is tightly constrained.
    letters = ["a"] * 50_000 + ["b"] * 50_000
    rng.shuffle(letters)
    return {"s": "".join(letters)}


def one_too_many(rng):
    # One a more than the pairs allow: the answer is -1.
    letters = ["a"] * 50_001 + ["b"] * 49_999
    rng.shuffle(letters)
    return {"s": "".join(letters)}
