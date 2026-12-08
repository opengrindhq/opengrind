"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_word(rng):
    # Fifty letters from three choices, so a word often matches a shifted copy of itself by chance.
    word = "".join(chr(97 + rng.int(0, 2)) for _ in range(50))
    return {"word": word, "k": rng.int(1, 50)}


def repeated_pair(rng):
    # The pair "ab" repeated, so every shift by an even number of letters brings the word back.
    return {"word": "ab" * 25, "k": 2}


def one_odd_letter(rng):
    # Forty-nine a's and one b at the end: no shift short of the full length brings the word back.
    return {"word": "a" * 49 + "b", "k": 7}
