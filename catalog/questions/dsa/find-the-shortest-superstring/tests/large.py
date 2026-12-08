"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_letters(rng):
    words = []
    while len(words) < 12:
        word = "".join(chr(97 + rng.int(0, 25)) for _ in range(20))
        if word not in words:
            words.append(word)
    return {"words": words}


def cut_from_one_text(rng):
    # Twelve windows of length 20 from one 100-letter text. Equal-length windows are never pieces of
    # each other, and neighbouring windows often overlap.
    text = "".join(chr(97 + rng.int(0, 25)) for _ in range(100))
    starts = rng.sample(range(0, 81), 12)
    return {"words": [text[s:s + 20] for s in starts]}
