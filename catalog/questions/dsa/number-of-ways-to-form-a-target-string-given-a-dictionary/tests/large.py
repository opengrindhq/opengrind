"""Generators for the large tests. Each takes the harness's seeded rng (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_ab(rng):
    # 1000 words of 1000 letters, each a or b, and a target of 1000 letters: a dense dictionary.
    words = ["".join("ab"[rng.int(0, 1)] for _ in range(1000)) for _ in range(1000)]
    target = "".join("ab"[rng.int(0, 1)] for _ in range(1000))
    return {"words": words, "target": target}


def all_a(rng):
    # Every word is the same and the target matches them all, so the count is 1000 to the power 1000.
    return {"words": ["a" * 1000] * 1000, "target": "a" * 1000}


def repeated_a_small(rng):
    # Forty identical words: the count, 40 to the power 40, is far above the modulus.
    return {"words": ["a" * 40] * 40, "target": "a" * 40}
