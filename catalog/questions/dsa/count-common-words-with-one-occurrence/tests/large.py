"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

LETTERS = "abcdefghijklmnopqrstuvwxyz"


def encode(n):
    # A distinct three-letter word for each number from 0 to 17575.
    return LETTERS[n // 676] + LETTERS[(n // 26) % 26] + LETTERS[n % 26]


def random_small(rng):
    # A thousand words in each list, drawn from a small pool, so most words repeat.
    pool = ["ab", "b", "cde", "e", "dd"]
    words1 = [pool[rng.int(0, 4)] for _ in range(1000)]
    words2 = [pool[rng.int(0, 4)] for _ in range(1000)]
    return {"words1": words1, "words2": words2}


def distinct_thousand(rng):
    # Every word in words1 appears once, and words2 overlaps it on about half its entries.
    order = list(range(1000))
    rng.shuffle(order)
    words1 = [encode(i) for i in order]
    words2 = [encode(j) for j in rng.sample(range(500, 1500), 1000)]
    return {"words1": words1, "words2": words2}


def long_words(rng):
    # Words of the full 30-letter length, drawn from four patterns, so repeats are common.
    pool = ["a" * 30, "b" * 30, "a" * 29 + "b", "ab" * 15]
    words1 = [pool[rng.int(0, 3)] for _ in range(1000)]
    words2 = [pool[rng.int(0, 3)] for _ in range(1000)]
    return {"words1": words1, "words2": words2}
