"""Generators for the word tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def letter_chain(rng):
    # One word of each length from 1 to 30, all of them made of the letter a.
    return {"words": ["a" * k for k in range(1, 31)]}


def ab_run(rng):
    # A word of the full length, 30 letters, built from fifteen copies of the two-letter word.
    return {"words": ["ab", "ab" * 15]}


def random_words(rng):
    # 10,000 different words of length 1 to 14 over three letters, under 100,000 letters in total. Many of them split into shorter words.
    seen = set()
    words = []
    while len(words) < 10_000:
        length = rng.int(1, 14)
        word = "".join("abc"[rng.int(0, 2)] for _ in range(length))
        if word not in seen:
            seen.add(word)
            words.append(word)
    return {"words": words}


def random_long(rng):
    # 3,000 different words of length 25 to 30 over two letters. Long words, so few can be built.
    seen = set()
    words = []
    while len(words) < 3_000:
        length = rng.int(25, 30)
        word = "".join("ab"[rng.int(0, 1)] for _ in range(length))
        if word not in seen:
            seen.add(word)
            words.append(word)
    return {"words": words}


def deep_no_answer(rng):
    # Every a-word up to 29 letters is listed, plus a 30-letter word that ends in b and cannot be built.
    # A search that tries every split of that word explores a huge number of cuts before it gives up.
    return {"words": ["a" * k for k in range(1, 30)] + ["a" * 29 + "b"]}
