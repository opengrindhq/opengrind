"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

WORDS = 50
LENGTH = 50


def large_alternating(rng):
    # Even-indexed words end with m, odd-indexed words are all b: exactly 25 matches for x = "m".
    return {
        "words": [("a" * 49 + "m") if i % 2 == 0 else ("b" * 50) for i in range(WORDS)],
        "x": "m",
    }


def large_random(rng):
    words = ["".join(chr(97 + rng.int(0, 25)) for _ in range(LENGTH)) for _ in range(WORDS)]
    return {"words": words, "x": chr(97 + rng.int(0, 25))}


def large_all_same(rng):
    return {"words": ["a" * LENGTH for _ in range(WORDS)], "x": "a"}
