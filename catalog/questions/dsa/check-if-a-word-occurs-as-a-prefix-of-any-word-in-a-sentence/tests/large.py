"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

ALPHABET = "abcdefghijklmnopqrstuvwxyz"


def _word(rng, lo, hi, letters):
    return "".join(letters[rng.int(0, len(letters) - 1)] for _ in range(rng.int(lo, hi)))


def random_sentence(rng):
    # Add random words until the next one would push the sentence past 100 letters.
    words = []
    length = 0
    while True:
        word = _word(rng, 1, 7, ALPHABET)
        added = len(word) + (1 if words else 0)
        if length + added > 100:
            break
        words.append(word)
        length += added
    return {"sentence": " ".join(words), "search_word": _word(rng, 1, 2, "ab")}


def repeated_word(rng):
    # 33 words of two letters with single spaces: 98 letters, and every word matches.
    return {"sentence": " ".join(["ab"] * 33), "search_word": "ab"}
