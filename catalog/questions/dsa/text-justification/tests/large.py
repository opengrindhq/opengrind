"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""

LETTERS = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ.,!?"


def random_word(rng, length):
    return "".join(LETTERS[rng.int(0, len(LETTERS) - 1)] for _ in range(length))


def random_text(rng):
    # 300 words of 1 to 20 characters, laid out at width 100.
    return {"words": [random_word(rng, rng.int(1, 20)) for _ in range(300)], "max_width": 100}


def single_letters(rng):
    # Single-character words pack many to a line, so most lines are spread out.
    return {"words": [random_word(rng, 1) for _ in range(300)], "max_width": 100}


def width_one(rng):
    # The narrowest width: every word gets its own line.
    return {"words": [random_word(rng, 1) for _ in range(300)], "max_width": 1}
