"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_text(rng):
    # A text of 500,000 letters from a two-letter alphabet, so both patterns keep turning up.
    s = "".join("ab"[rng.int(0, 1)] for _ in range(500000))
    a = "".join("ab"[rng.int(0, 1)] for _ in range(2))
    b = "".join("ab"[rng.int(0, 1)] for _ in range(3))
    return {"s": s, "a": a, "b": b, "k": rng.int(1, 500000)}


def all_same(rng):
    # One letter repeated: every position is a match for both patterns, so the answer is the whole range.
    return {"s": "a" * 500000, "a": "a", "b": "a", "k": 1}


def repeating_abc(rng):
    # The letters a, b, c repeating: many matches of each pattern, spread evenly through the text.
    return {"s": ("abc" * 166667)[:500000], "a": "cab", "b": "bca", "k": 2}
