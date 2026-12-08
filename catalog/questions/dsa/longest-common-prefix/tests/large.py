"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

WORDS = 200
LIMIT = 200


def shared_stem(rng):
    # A long stem shared by every word, then a random tail of random length.
    stem_len = rng.int(120, 150)
    stem = "".join(chr(rng.int(97, 122)) for _ in range(stem_len))
    strs = []
    for _ in range(WORDS):
        tail = "".join(chr(rng.int(97, 122)) for _ in range(rng.int(0, LIMIT - stem_len)))
        strs.append(stem + tail)
    return {"strs": strs}


def scattered(rng):
    # Random words of random lengths, so their first letters usually disagree.
    strs = []
    for _ in range(WORDS):
        strs.append("".join(chr(rng.int(97, 122)) for _ in range(rng.int(0, LIMIT))))
    return {"strs": strs}


def limit_words(rng):
    # Two hundred words of two hundred letters: all z, except one that differs at its last letter.
    strs = ["z" * LIMIT for _ in range(WORDS - 1)] + ["z" * (LIMIT - 1) + "y"]
    rng.shuffle(strs)
    return {"strs": strs}
