"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""

LETTERS = "abcdefghijklmnopqrstuvwxyz"


def wide_mix(rng):
    # 37 a (odd), 40 b (even) and 23 c (odd) in random order: 100 letters in all.
    letters = ["a"] * 37 + ["b"] * 40 + ["c"] * 23
    rng.shuffle(letters)
    return {"s": "".join(letters)}


def big_counts(rng):
    # 49 x (odd), 50 y (even) and one w (odd) in random order: 100 letters in all.
    letters = ["x"] * 49 + ["y"] * 50 + ["w"]
    rng.shuffle(letters)
    return {"s": "".join(letters)}


def alphabet_random(rng):
    # Two fixed letters guarantee one even count (a, twice) and one odd count (b, once); the other letters vary.
    letters = ["a", "a", "b"]
    for ch in LETTERS[2:]:
        letters += [ch] * rng.int(0, 3)
    rng.shuffle(letters)
    return {"s": "".join(letters)}
