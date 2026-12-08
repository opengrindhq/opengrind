"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

LETTERS = "abcdefghijklmnopqrstuvwxyz"
LIMIT = 100_000


def _word(rng, lo, hi):
    return "".join(LETTERS[rng.int(0, 25)] for _ in range(rng.int(lo, hi)))


def random_text(rng):
    # A few thousand words of mixed length, drawn with repeats, separated by one or two spaces.
    vocab = [_word(rng, 1, 6) for _ in range(5000)]
    out, total = [], 0
    while True:
        word = vocab[rng.int(0, 4999)]
        if total + len(word) + 2 > LIMIT:
            break
        out.append(word + " " * rng.int(1, 2))
        total += len(word) + 2
    return {"s": "".join(out)}


def distinct_words(rng):
    # Four-letter words, one space apart: about twenty thousand words, almost all different.
    out, total = [], 0
    while True:
        word = _word(rng, 4, 4)
        if total + len(word) + 1 > LIMIT:
            break
        out.append(word + " ")
        total += len(word) + 1
    return {"s": "".join(out)}


def max_size_run(rng):
    # The longest allowed string: one word, repeated.
    return {"s": "x " * 50_000}
