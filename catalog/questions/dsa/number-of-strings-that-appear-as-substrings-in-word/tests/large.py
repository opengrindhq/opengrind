"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_mix(rng):
    # 100 patterns of random length, each over a two-letter alphabet, against a word at the length limit.
    patterns = ["".join("ab"[rng.int(0, 1)] for _ in range(rng.int(1, 100))) for _ in range(100)]
    word = "".join("ab"[rng.int(0, 1)] for _ in range(100))
    return {"patterns": patterns, "word": word}


def full_copies(rng):
    # Every pattern is the whole word, repeated at the limits: every entry counts.
    return {"patterns": ["a" * 100] * 100, "word": "a" * 100}


def short_patterns(rng):
    # Two-letter patterns against a word at the length limit, so many of them show up somewhere.
    patterns = ["".join("ab"[rng.int(0, 1)] for _ in range(2)) for _ in range(100)]
    word = "".join("ab"[rng.int(0, 1)] for _ in range(100))
    return {"patterns": patterns, "word": word}
