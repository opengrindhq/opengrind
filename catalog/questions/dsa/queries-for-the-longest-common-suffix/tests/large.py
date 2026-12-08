"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

LETTERS = "abcde"


def long_words(rng):
    # Every word is 5000 letters, the limit, over a two-letter alphabet, so the endings tie often.
    container = ["".join("ab"[rng.int(0, 1)] for _ in range(5000)) for _ in range(100)]
    query = ["".join("ab"[rng.int(0, 1)] for _ in range(5000)) for _ in range(100)]
    return {"words_container": container, "words_query": query}


def random_words(rng):
    # Ten thousand words of random length on each side, so the answers vary a lot.
    container = ["".join(LETTERS[rng.int(0, 4)] for _ in range(rng.int(1, 90))) for _ in range(10000)]
    query = ["".join(LETTERS[rng.int(0, 4)] for _ in range(rng.int(1, 90))) for _ in range(10000)]
    return {"words_container": container, "words_query": query}


def shared_tails(rng):
    # Most words end in one of twenty shared tails, so several container words often tie on the ending.
    tails = ["".join("xyz"[rng.int(0, 2)] for _ in range(rng.int(6, 12))) for _ in range(20)]
    container = [
        "".join("xyz"[rng.int(0, 2)] for _ in range(rng.int(20, 30))) + tails[rng.int(0, 19)]
        for _ in range(10000)
    ]
    query = [
        "".join("xyz"[rng.int(0, 2)] for _ in range(rng.int(1, 20))) + tails[rng.int(0, 19)]
        for _ in range(10000)
    ]
    return {"words_container": container, "words_query": query}
