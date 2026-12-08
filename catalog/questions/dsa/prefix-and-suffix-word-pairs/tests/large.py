"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def all_same(rng):
    # Every pair matches, so the answer is N choose 2, more than a 32-bit count can hold.
    return {"words": ["a"] * N}


def random_short(rng):
    # Words of one to four letters from a two-letter alphabet, so many are starts and ends of later words.
    words = []
    for _ in range(N):
        length = rng.int(1, 4)
        words.append("".join("ab"[rng.int(0, 1)] for _ in range(length)))
    return {"words": words}


def long_words(rng):
    # One word at the length limit, with its halves and its first and last letters, so the matches run long.
    base = "".join("ab"[rng.int(0, 1)] for _ in range(N))
    return {"words": [base, base[:50_000], base[-50_000:], base[:1], base[-1:]]}
