"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_words(rng):
    letters = list("abcdefghijklmnopqrstuvwxyz")
    rng.shuffle(letters)
    words = []
    for _ in range(100):
        length = rng.int(1, 20)
        words.append("".join(letters[rng.int(0, 25)] for _ in range(length)))
    return {"words": words, "order": "".join(letters)}


def wide_sorted(rng):
    letters = list("abcdefghijklmnopqrstuvwxyz")
    rng.shuffle(letters)
    rank = {ch: i for i, ch in enumerate(letters)}
    words = ["".join(letters[rng.int(0, 25)] for _ in range(20)) for _ in range(100)]
    words.sort(key=lambda w: [rank[c] for c in w])
    return {"words": words, "order": "".join(letters)}
