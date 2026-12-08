"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

LETTERS = "abcdefghijklmnopqrstuvwxyz"
SEPARATORS = ".,|$#@"


def random_words(rng):
    # 100 random words of 1 to 20 characters, with a random separator from the allowed set.
    chars = LETTERS + SEPARATORS
    separator = SEPARATORS[rng.int(0, len(SEPARATORS) - 1)]
    words = []
    for _ in range(100):
        length = rng.int(1, 20)
        words.append("".join(chars[rng.int(0, len(chars) - 1)] for _ in range(length)))
    return {"words": words, "separator": separator}


def separators_only(rng):
    # Every word is made of separators only, so every piece is empty and the answer is empty.
    return {"words": ["#" * 20 for _ in range(100)], "separator": "#"}


def long_pieces(rng):
    # 100 words of 20 characters, each cut into several pieces by a dot every fifth position.
    words = []
    for i in range(100):
        words.append("".join("." if (i + j) % 5 == 0 else LETTERS[(i + j) % 26] for j in range(20)))
    return {"words": words, "separator": "."}
