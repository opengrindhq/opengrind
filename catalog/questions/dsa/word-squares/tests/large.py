"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_four(rng):
    # 1000 distinct four-letter words over the whole alphabet.
    words = []
    seen = {}
    while len(words) < 1000:
        word = ""
        for _ in range(4):
            word += chr(rng.int(97, 122))
        if word not in seen:
            seen[word] = True
            words.append(word)
    return {"words": words}


def random_three(rng):
    # 1000 distinct three-letter words over the whole alphabet: many squares share their rows.
    words = []
    seen = {}
    while len(words) < 1000:
        word = ""
        for _ in range(3):
            word += chr(rng.int(97, 122))
        if word not in seen:
            seen[word] = True
            words.append(word)
    return {"words": words}


def small_four(rng):
    # 25 distinct four-letter words over the letters a to e, so a few squares appear.
    words = []
    seen = {}
    while len(words) < 25:
        word = ""
        for _ in range(4):
            word += chr(rng.int(97, 101))
        if word not in seen:
            seen[word] = True
            words.append(word)
    return {"words": words}
