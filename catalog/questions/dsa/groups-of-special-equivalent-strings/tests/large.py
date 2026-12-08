"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 1000
L = 20
LETTERS = "abcdefghijklmnopqrstuvwxyz"


def random_words(rng):
    # Only two letters, so some words are alike and many are not.
    return {"words": ["".join("ab"[rng.int(0, 1)] for _ in range(L)) for _ in range(N)]}


def shuffled_families(rng):
    # A few base words, each shuffled inside its even and odd positions: many alike words in a few groups.
    bases = ["".join(LETTERS[rng.int(0, 25)] for _ in range(L)) for _ in range(7)]
    words = []
    for _ in range(N):
        base = bases[rng.int(0, len(bases) - 1)]
        even = list(base[0::2])
        odd = list(base[1::2])
        rng.shuffle(even)
        rng.shuffle(odd)
        out = [""] * L
        out[0::2] = even
        out[1::2] = odd
        words.append("".join(out))
    return {"words": words}


def same_word(rng):
    word = "".join(LETTERS[rng.int(0, 25)] for _ in range(L))
    return {"words": [word] * N}
