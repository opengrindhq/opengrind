"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

LETTERS = "abcdefghjklmnopqrstuvwxyz"  # every lowercase letter except i


def random_keys(rng):
    # The limit length: a random mix of letters and faulty presses, starting with a letter.
    chars = [LETTERS[rng.int(0, 24)]]
    for _ in range(99):
        chars.append("i" if rng.int(0, 4) == 0 else LETTERS[rng.int(0, 24)])
    return {"s": "".join(chars)}


def all_i_after_first(rng):
    # One letter, then 99 faulty presses: the answer is that letter.
    return {"s": "a" + "i" * 99}


def alternate_keys(rng):
    # A letter, then a letter and a press over and over: the screen flips almost every step.
    return {"s": "b" + "xi" * 49 + "x"}
