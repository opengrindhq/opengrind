"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

ALPHA = "abcdefghijklmnopqrstuvwxyz"


def _word(rng, length):
    return "".join(ALPHA[rng.int(0, 25)] for _ in range(length))


def _unique_words(rng, count, lo, hi, taken):
    words = []
    while len(words) < count:
        w = _word(rng, rng.int(lo, hi))
        if w not in taken:
            taken[w] = True
            words.append(w)
    return words


def random_true(rng):
    # 1000 random words; the string is built by joining random words from the list, up to 300 letters.
    words = _unique_words(rng, 1000, 1, 20, {})
    parts, total = [], 0
    while True:
        w = words[rng.int(0, len(words) - 1)]
        if total + len(w) > 300:
            break
        parts.append(w)
        total += len(w)
    return {"s": "".join(parts), "word_dict": words}


def exponential_false(rng):
    # Plain search tries every way to cut 299 a's; the final b can never be cut, so the answer is false.
    return {"s": "a" * 299 + "b", "word_dict": ["a", "aa"]}


def long_words(rng):
    # The string is 15 words of 20 letters each, in random order; the list also holds 985 shorter words.
    taken = {}
    long_ones = _unique_words(rng, 15, 20, 20, taken)
    others = _unique_words(rng, 985, 1, 20, taken)
    pieces = long_ones[:]
    rng.shuffle(pieces)
    return {"s": "".join(pieces), "word_dict": long_ones + others}
