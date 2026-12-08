"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

LETTERS = "abc"


def large_mixed(rng):
    # 2,500 two-letter words, shuffled, sit at the start of the text, then 5,000 letters of filler.
    words = ["".join(LETTERS[rng.int(0, 2)] for _ in range(2)) for _ in range(2500)]
    rng.shuffle(words)
    filler = "".join(LETTERS[rng.int(0, 2)] for _ in range(5000))
    return {"s": "".join(words) + filler, "words": words}


def large_repeat(rng):
    # One 30-letter word, 333 times: the text is 10,000 letters, so 11 starts match.
    return {"s": "a" * 10_000, "words": ["a" * 30] * 333}


def large_sparse(rng):
    # 100 random 30-letter words in random text: almost no run matches.
    words = ["".join(LETTERS[rng.int(0, 2)] for _ in range(30)) for _ in range(100)]
    text = "".join(LETTERS[rng.int(0, 2)] for _ in range(10_000))
    return {"s": text, "words": words}
